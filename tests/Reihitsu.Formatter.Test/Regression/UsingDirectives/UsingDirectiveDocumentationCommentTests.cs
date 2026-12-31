using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.UsingDirectives;

/// <summary>
/// Full-pipeline tests for a documentation comment behind a using directive: it trails the directive as an ordinary comment
/// does and moves with it, unless sorting would make it document a type
/// </summary>
[TestClass]
public class UsingDirectiveDocumentationCommentTests : FormatterTestsBase
{
    #region Tests

    /// <summary>
    /// Verifies the example of FMT-USING-006: comments of both forms move with the directives they were written behind, and a
    /// directive behind a comment starts its own line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-USING-006")]
    public void CommentsMoveWithTheDirectivesTheyTrail()
    {
        // Arrange
        const string input = """
                             using System.Text; /// text
                             using System.Linq; /** linq */
                             using System; /** sys */ using System.IO;

                             namespace N;

                             class C
                             {
                                 int x;
                             }
                             """;
        const string expected = """
                                using System; /** sys */
                                using System.IO;
                                using System.Linq; /** linq */
                                using System.Text; /// text

                                namespace N;

                                class C
                                {
                                    int x;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the example of FMT-USING-006: a comment that would document the type behind the block gets a line of its own
    /// above its directive
    /// </summary>
    [TestMethod]
    [Requirement("FMT-USING-006")]
    [Requirement("FMT-DOC-015")]
    public void CommentOfTheDirectiveThatBecomesTheLastOneIsPlacedAboveItInFrontOfAType()
    {
        // Arrange
        const string input = """
                             using System.Text; /// text
                             using System.Linq;

                             class C
                             {
                                 int x;
                             }
                             """;
        const string expected = """
                                using System.Linq;

                                /// text
                                using System.Text;

                                class C
                                {
                                    int x;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the other side of FMT-USING-006: a comment that an ordinary comment detaches from the type's documentation
    /// stays behind the last directive
    /// </summary>
    [TestMethod]
    [Requirement("FMT-USING-006")]
    public void DetachedCommentOfTheDirectiveThatBecomesTheLastOneStaysBehindIt()
    {
        // Arrange
        const string input = """
                             using System.Text; /// text
                             using System.Linq;

                             // note
                             /// <summary>
                             /// S
                             /// </summary>
                             class C
                             {
                                 int x;
                             }
                             """;
        const string expected = """
                                using System.Linq;
                                using System.Text; /// text

                                // note
                                /// <summary>
                                /// S
                                /// </summary>
                                class C
                                {
                                    int x;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the example of FMT-USING-006: an ordinary comment stays behind the directive while the documentation comment
    /// behind it is placed above, below the blank line in front of the new group
    /// </summary>
    [TestMethod]
    [Requirement("FMT-USING-006")]
    public void CommentPlacedAboveItsDirectiveUsesTheBlankLineOfTheNewGroup()
    {
        // Arrange
        const string input = """
                             using Microsoft.Win32; /* c */ /** a */
                             using System.Text;
                             using System.Linq;

                             class C
                             {
                                 int x;
                             }
                             """;
        const string expected = """
                                using System.Linq;
                                using System.Text;

                                /** a */
                                using Microsoft.Win32; /* c */

                                class C
                                {
                                    int x;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the example of FMT-USING-006: a comment that already leads the directive stays above the comment that is placed
    /// above the directive
    /// </summary>
    [TestMethod]
    [Requirement("FMT-USING-006")]
    public void CommentPlacedAboveItsDirectiveGoesBelowTheCommentThatLeadsTheDirective()
    {
        // Arrange
        const string input = """
                             using System.Linq;

                             // About Text
                             using System.Text; /// a
                             using System.IO;

                             class C
                             {
                                 int x;
                             }
                             """;
        const string expected = """
                                using System.IO;
                                using System.Linq;

                                // About Text
                                /// a
                                using System.Text;

                                class C
                                {
                                    int x;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the example of FMT-USING-006: a comment behind the block's last directive, in front of a namespace, belongs to
    /// that directive and moves with it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-USING-006")]
    [Requirement("FMT-PIPE-030")]
    public void CommentBehindTheLastDirectiveInFrontOfANamespaceMovesWithItsDirective()
    {
        // Arrange
        const string input = """
                             using System.Text;
                             using System; /// s

                             namespace N;

                             class C
                             {
                                 int x;
                             }
                             """;
        const string expected = """
                                using System; /// s
                                using System.Text;

                                namespace N;

                                class C
                                {
                                    int x;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the example of FMT-DOC-003: the text of a <c>///</c> comment that sorting puts on a line of its own stays as
    /// written, because the comment documents nothing
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-003")]
    public void TextOfTheCommentPlacedAboveItsDirectiveStaysAsWritten()
    {
        // Arrange
        const string input = """
                             using System.Text; ///<summary>a</summary>
                             using System.Linq;

                             class C
                             {
                                 int A;
                             }
                             """;
        const string expected = """
                                using System.Linq;

                                ///<summary>a</summary>
                                using System.Text;

                                class C
                                {
                                    int A;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the example of SHARED-USING-008: a block whose directives have documentation comments behind them and whose
    /// blank lines stand between its groups only is organized
    /// </summary>
    [TestMethod]
    [Requirement("SHARED-USING-008")]
    public void OrganizedBlockWithTrailingCommentsIsUnchanged()
    {
        // Arrange
        const string input = """
                             using System; /// x
                             using System.Linq; /** y */

                             using Microsoft.CodeAnalysis;

                             class C
                             {
                                 int x;
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that a blank line behind a comment that trails a directive is removed inside a group
    /// </summary>
    [TestMethod]
    [Requirement("SHARED-USING-008")]
    [Requirement("FMT-USING-005")]
    public void BlankLineBehindACommentInsideAGroupIsRemoved()
    {
        // Arrange
        const string input = """
                             using System; /// x

                             using System.Linq;

                             class C
                             {
                                 int x;
                             }
                             """;
        const string expected = """
                                using System; /// x
                                using System.Linq;

                                class C
                                {
                                    int x;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a missing blank line between two groups goes behind the comment that trails the first group's last
    /// directive
    /// </summary>
    [TestMethod]
    [Requirement("SHARED-USING-008")]
    [Requirement("FMT-USING-005")]
    public void BlankLineBehindACommentIsInsertedBetweenTwoGroups()
    {
        // Arrange
        const string input = """
                             using System; /** x */
                             using Microsoft.CodeAnalysis;

                             class C
                             {
                                 int x;
                             }
                             """;
        const string expected = """
                                using System; /** x */

                                using Microsoft.CodeAnalysis;

                                class C
                                {
                                    int x;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that in a block with a comment behind each directive the blank line inside a group goes and the one between two
    /// groups stays
    /// </summary>
    [TestMethod]
    [Requirement("FMT-USING-005")]
    [Requirement("FMT-DOC-014")]
    public void BlankLinesBetweenDirectivesWithCommentsAreDecidedByTheGroups()
    {
        // Arrange
        const string input = """
                             using System; /// x

                             using System.Linq; /** y */

                             using Microsoft.Win32;

                             class C
                             {
                                 int _a;
                             }
                             """;
        const string expected = """
                                using System; /// x
                                using System.Linq; /** y */

                                using Microsoft.Win32;

                                class C
                                {
                                    int _a;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a comment behind the last directive moves with that directive when an attribute list of the assembly
    /// follows the block, and one behind the directive that becomes the last one stays behind it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-USING-006")]
    public void CommentInFrontOfAGlobalAttributeListMovesWithItsDirective()
    {
        // Arrange
        const string input = """
                             using System.Text; /// t
                             using System; /// s

                             [assembly: CLSCompliant(true)]
                             """;
        const string expected = """
                                using System; /// s
                                using System.Text; /// t

                                [assembly: CLSCompliant(true)]
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that comments behind the directives of a block-scoped namespace move with them, the one behind the last
    /// directive, which documents the type behind the block, leads that type, and the one that would document the type after
    /// sorting is placed above its directive
    /// </summary>
    [TestMethod]
    [Requirement("FMT-USING-006")]
    [Requirement("FMT-DOC-001")]
    [Requirement("FMT-DOC-015")]
    public void CommentsInsideABlockScopedNamespaceMoveWithTheirDirectives()
    {
        // Arrange
        const string input = """
                             namespace N
                             {
                                 using System.Text; /** t */
                                 using System.IO; /** i */
                                 using System; /** s */

                                 class C
                                 {
                                     int _x;
                                 }
                             }
                             """;
        const string expected = """
                                namespace N
                                {
                                    using System;
                                    using System.IO; /** i */

                                    /** t */
                                    using System.Text;

                                    /** s */
                                    class C
                                    {
                                        int _x;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a comment behind a directive goes with that directive, while an ordinary comment on the line below stays
    /// with the directive it leads
    /// </summary>
    [TestMethod]
    [Requirement("FMT-USING-006")]
    public void CommentThatLeadsADirectiveOnALineOfItsOwnStaysAboveIt()
    {
        // Arrange
        const string input = """
                             using System.Text; /// a
                             // lead
                             using System.Linq;

                             namespace N;

                             class C
                             {
                                 int x;
                             }
                             """;
        const string expected = """
                                // lead
                                using System.Linq;
                                using System.Text; /// a

                                namespace N;

                                class C
                                {
                                    int x;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a <c>#pragma</c> directive between the block and the type detaches no comment: the comment that would
    /// document the type is placed above its directive
    /// </summary>
    [TestMethod]
    [Requirement("FMT-USING-006")]
    [Requirement("FMT-DOC-015")]
    public void CommentIsPlacedAboveItsDirectiveWhenAPragmaStandsInFrontOfTheType()
    {
        // Arrange
        const string input = """
                             using System.Text; /// t
                             using System.Linq;

                             #pragma warning disable CS1591
                             class C
                             {
                                 int x;
                             }
                             """;
        const string expected = """
                                using System.Linq;

                                /// t
                                using System.Text;

                                #pragma warning disable CS1591
                                class C
                                {
                                    int x;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that several comments behind one directive that would document the type each get a line of their own above the
    /// directive, in their order
    /// </summary>
    [TestMethod]
    [Requirement("FMT-USING-006")]
    public void EachOfSeveralCommentsIsPlacedOnALineOfItsOwnAboveItsDirective()
    {
        // Arrange
        const string input = """
                             using System.Text; /** a */ /** b */
                             using System.Linq;

                             class C
                             {
                                 int x;
                             }
                             """;
        const string expected = """
                                using System.Linq;

                                /** a */
                                /** b */
                                using System.Text;

                                class C
                                {
                                    int x;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that comments behind the directives move with them when the file ends behind the block
    /// </summary>
    [TestMethod]
    [Requirement("FMT-USING-006")]
    public void CommentsMoveWithTheirDirectivesAtTheEndOfTheFile()
    {
        // Arrange
        const string input = """
                             using System.Text; /// t
                             using System; /// s
                             """;
        const string expected = """
                                using System; /// s
                                using System.Text; /// t
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the example of FMT-USING-006: the comment in front of an ordinary comment moves above its directive too, because it
    /// would document the type once the comment behind the ordinary one has moved
    /// </summary>
    [TestMethod]
    [Requirement("FMT-USING-006")]
    [Requirement("FMT-DOC-015")]
    public void BothCommentsAroundAnOrdinaryCommentArePlacedAboveTheirDirective()
    {
        // Arrange
        const string input = """
                             using System.Text; /** a */ /* b */ /// c
                             using System.Linq;

                             class C
                             {
                                 int x;
                             }
                             """;
        const string expected = """
                                using System.Linq;

                                /** a */
                                /// c
                                using System.Text; /* b */

                                class C
                                {
                                    int x;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that two <c>/** */</c> comments around an ordinary comment both move above their directive
    /// </summary>
    [TestMethod]
    [Requirement("FMT-USING-006")]
    [Requirement("FMT-DOC-015")]
    public void BothDelimitedCommentsAroundAnOrdinaryCommentArePlacedAboveTheirDirective()
    {
        // Arrange
        const string input = """
                             using System.Text; /** a */ /* b */ /** c */
                             using System.Linq;

                             class C
                             {
                                 int x;
                             }
                             """;
        const string expected = """
                                using System.Linq;

                                /** a */
                                /** c */
                                using System.Text; /* b */

                                class C
                                {
                                    int x;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that each of three documentation comments moves above its directive, although an ordinary comment stands behind each
    /// of the first two, and that the ordinary comments stay
    /// </summary>
    [TestMethod]
    [Requirement("FMT-USING-006")]
    [Requirement("FMT-DOC-015")]
    public void EveryCommentIsPlacedAboveItsDirectiveWhereOrdinaryCommentsStandBetweenThem()
    {
        // Arrange
        const string input = """
                             using System.Text; /** a */ /* b */ /** c */ /* d */ /// e
                             using System.Linq;

                             class C
                             {
                                 int x;
                             }
                             """;
        const string expected = """
                                using System.Linq;

                                /** a */
                                /** c */
                                /// e
                                using System.Text; /* b */ /* d */

                                class C
                                {
                                    int x;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the comments around an ordinary comment move above their directive at its indentation inside a block-scoped
    /// namespace
    /// </summary>
    [TestMethod]
    [Requirement("FMT-USING-006")]
    [Requirement("FMT-DOC-015")]
    public void BothCommentsAroundAnOrdinaryCommentArePlacedAboveTheirDirectiveInsideANamespace()
    {
        // Arrange
        const string input = """
                             namespace N
                             {
                                 using System.Text; /** a */ /* b */ /// c
                                 using System.Linq;

                                 class C
                                 {
                                     int _x;
                                 }
                             }
                             """;
        const string expected = """
                                namespace N
                                {
                                    using System.Linq;

                                    /** a */
                                    /// c
                                    using System.Text; /* b */

                                    class C
                                    {
                                        int _x;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the comment in front of an ordinary comment stays behind its directive when the type has a documentation comment
    /// of its own, from which the ordinary comment detaches it, while the comment behind the ordinary one moves
    /// </summary>
    [TestMethod]
    [Requirement("FMT-USING-006")]
    [Requirement("FMT-DOC-015")]
    public void CommentDetachedFromTheCommentOfTheTypeStaysWhileTheOneBehindTheOrdinaryCommentMoves()
    {
        // Arrange
        const string input = """
                             using System.Text; /** a */ /* b */ /// c
                             using System.Linq;

                             /// S
                             class C
                             {
                                 int x;
                             }
                             """;
        const string expected = """
                                using System.Linq;

                                /// c
                                using System.Text; /** a */ /* b */

                                /// S
                                class C
                                {
                                    int x;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that all comments stay behind their directive when an ordinary comment on its own line detaches them from the
    /// documentation comment of the type
    /// </summary>
    [TestMethod]
    [Requirement("FMT-USING-006")]
    public void EveryCommentStaysBehindItsDirectiveWhenACommentLineDetachesThemFromTheCommentOfTheType()
    {
        // Arrange
        const string input = """
                             using System.Text; /** a */ /* b */ /// c
                             using System.Linq;

                             // note
                             /// S
                             class C
                             {
                                 int x;
                             }
                             """;
        const string expected = """
                                using System.Linq;
                                using System.Text; /** a */ /* b */ /// c

                                // note
                                /// S
                                class C
                                {
                                    int x;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that several comments travel with their directive in front of a namespace, and that the comment on a line of its own
    /// below them leads the next directive
    /// </summary>
    [TestMethod]
    [Requirement("FMT-USING-006")]
    [Requirement("FMT-DOC-014")]
    public void SeveralCommentsMoveWithTheirDirectiveInFrontOfANamespace()
    {
        // Arrange
        const string input = """
                             using System.Text; /** a */ /* b */ /// c
                             // d
                             using System.Linq;

                             namespace N;

                             class C
                             {
                                 int x;
                             }
                             """;
        const string expected = """
                                // d
                                using System.Linq;
                                using System.Text; /** a */ /* b */ /// c

                                namespace N;

                                class C
                                {
                                    int x;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a comment on a line of its own below several comments leads the next directive, while the documentation comments
    /// move above their own directive in front of a type
    /// </summary>
    [TestMethod]
    [Requirement("FMT-USING-006")]
    [Requirement("FMT-DOC-015")]
    public void CommentLineBelowCommentsThatMoveAboveTheirDirectiveLeadsTheNextDirective()
    {
        // Arrange
        const string input = """
                             using System.Text; /** a */ /* b */ /// c
                             // d
                             using System.Linq;

                             class C
                             {
                                 int x;
                             }
                             """;
        const string expected = """
                                // d
                                using System.Linq;

                                /** a */
                                /// c
                                using System.Text; /* b */

                                class C
                                {
                                    int x;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the single space in front of a comment when the documentation comments behind a directive move above it: the space in front of
    /// an ordinary comment stays, the one in front of a comment that moves goes with it
    /// </summary>
    /// <param name="comments">The text behind the directive</param>
    /// <param name="moved">The comments above the directive as laid out</param>
    /// <param name="kept">The text behind the directive as laid out</param>
    [TestMethod]
    [DataRow(" /** a */ // b", "/** a */", " // b", DisplayName = "Single-line comment behind it")]
    [DataRow(" /** a */ /* b */", "/** a */", " /* b */", DisplayName = "Delimited comment behind it")]
    [DataRow(" /* x */ /** a */ // b", "/** a */", " /* x */ // b", DisplayName = "Ordinary comments on both sides")]
    [DataRow(" /** a */ /** c */ // b", "/** a */\n/** c */", " // b", DisplayName = "Two comments that move")]
    [DataRow("/** a */ // b", "/** a */", " // b", DisplayName = "Space behind only")]
    [Requirement("FMT-USING-006")]
    [Requirement("FMT-SPACE-046")]
    public void SpaceInFrontOfACommentThatMovesAwayGoesWithIt(string comments, string moved, string kept)
    {
        AssertCommentsBehindADirectiveMove(comments, moved, kept);
    }

    /// <summary>
    /// Verifies several spaces in front of the comments behind a directive when the documentation comments move above it: the spaces directly
    /// in front of an ordinary comment stay as written, and those in front of a comment that moves go with it
    /// </summary>
    /// <param name="comments">The text behind the directive</param>
    /// <param name="moved">The comments above the directive as laid out</param>
    /// <param name="kept">The text behind the directive as laid out</param>
    [TestMethod]
    [DataRow("    /** a */ // b", "/** a */", " // b", DisplayName = "Several spaces in front")]
    [DataRow(" /** a */    // b", "/** a */", "    // b", DisplayName = "Several spaces behind")]
    [DataRow("/** a */    // b", "/** a */", "    // b", DisplayName = "Several spaces behind only")]
    [DataRow("    /** a */ /* b */", "/** a */", " /* b */", DisplayName = "Several spaces in front, delimited comment behind it")]
    [DataRow("    /* x */   /** a */  // c", "/** a */", "    /* x */  // c", DisplayName = "Several spaces around ordinary comments on both sides")]
    [DataRow("    /** a */   /** b */  // c", "/** a */\n/** b */", "  // c", DisplayName = "Several spaces around two comments that move")]
    [DataRow("    /** a */   /* b */  /// c", "/** a */\n/// c", "   /* b */", DisplayName = "Several spaces around an ordinary comment between two that move")]
    [DataRow("    /* x *//** a */// c", "/** a */", "    /* x */// c", DisplayName = "Several spaces in front of the first of two ordinary comments only")]
    [Requirement("FMT-USING-006")]
    [Requirement("FMT-SPACE-046")]
    public void SeveralSpacesInFrontOfACommentThatMovesAwayGoWithIt(string comments, string moved, string kept)
    {
        AssertCommentsBehindADirectiveMove(comments, moved, kept);
    }

    /// <summary>
    /// Verifies an ordinary comment without a space between it and the documentation comment in front of it, which moves above the directive:
    /// where only the comment that moves has spaces in front of it, one space stays, and where no space stands in either place, the ordinary
    /// comment gets the space it lacks
    /// </summary>
    /// <param name="comments">The text behind the directive</param>
    /// <param name="moved">The comments above the directive as laid out</param>
    /// <param name="kept">The text behind the directive as laid out</param>
    [TestMethod]
    [DataRow(" /** a */// b", "/** a */", " // b", DisplayName = "Space in front only")]
    [DataRow("    /** a */// b", "/** a */", " // b", DisplayName = "Several spaces in front only")]
    [DataRow("/** a */    /** b */// c", "/** a */\n/** b */", " // c", DisplayName = "Several spaces between two comments that move only")]
    [DataRow("    /** a */   /** b */// c", "/** a */\n/** b */", " // c", DisplayName = "Several spaces in front of each of two comments that move only")]
    [DataRow("    /* x */   /** a */// c", "/** a */", "    /* x */ // c", DisplayName = "Several spaces in front only, ordinary comments on both sides")]
    [DataRow("    /** a *//* b *//// c", "/** a */\n/// c", " /* b */", DisplayName = "Several spaces in front only, ordinary comment between two that move")]
    [DataRow("/** a */// b", "/** a */", " // b", DisplayName = "No space")]
    [Requirement("FMT-USING-006")]
    [Requirement("FMT-SPACE-046")]
    public void OrdinaryCommentDirectlyBehindACommentThatMovesAwayGetsOneSpace(string comments, string moved, string kept)
    {
        AssertCommentsBehindADirectiveMove(comments, moved, kept);
    }

    /// <summary>
    /// Verifies that a <c>///</c> comment placed above its directive forms one comment with the <c>///</c> comment that leads the
    /// directive, in the tree of every phase as in its text
    /// </summary>
    [TestMethod]
    [Requirement("FMT-PIPE-021")]
    [Requirement("FMT-PIPE-004")]
    [Requirement("FMT-USING-006")]
    public void CommentPlacedBelowASingleLineDocumentationCommentFormsOneCommentWithIt()
    {
        // Arrange
        const string input = """
                             using System;
                             /// v9
                             using System.Text; /// a9
                             using System.Linq;
                             class C { int _a; }
                             """;
        const string expected = """
                                using System;
                                using System.Linq;

                                /// v9
                                /// a9
                                using System.Text;

                                class C
                                {
                                    int _a;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an element whose start tag leads the directive and whose end tag stands in the comment behind it keeps
    /// its text as written where the two comments become one, because the comment documents nothing
    /// </summary>
    [TestMethod]
    [Requirement("FMT-PIPE-021")]
    [Requirement("FMT-PIPE-004")]
    [Requirement("FMT-USING-006")]
    [Requirement("FMT-DOC-003")]
    public void ElementSplitOverTheLeadingAndTheTrailingCommentKeepsItsText()
    {
        // Arrange
        const string input = """
                             using System;
                             /// <summary>x
                             using System.Text; /// y</summary>
                             using System.Linq;
                             class C { int _a; }
                             """;
        const string expected = """
                                using System;
                                using System.Linq;

                                /// <summary>x
                                /// y</summary>
                                using System.Text;

                                class C
                                {
                                    int _a;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a <c>/** */</c> comment placed below a <c>///</c> comment that leads the directive stays a comment of its own
    /// </summary>
    [TestMethod]
    [Requirement("FMT-PIPE-021")]
    [Requirement("FMT-PIPE-004")]
    [Requirement("FMT-USING-006")]
    public void DelimitedCommentPlacedBelowASingleLineDocumentationCommentStaysACommentOfItsOwn()
    {
        // Arrange
        const string input = """
                             using System;
                             /// v9
                             using System.Text; /** a9 */
                             using System.Linq;
                             class C { int _a; }
                             """;
        const string expected = """
                                using System;
                                using System.Linq;

                                /// v9
                                /** a9 */
                                using System.Text;

                                class C
                                {
                                    int _a;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that two directives of one line are separated when the comment of the second gets a line of its own above it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-USING-006")]
    [Requirement("FMT-USING-008")]
    [Requirement("FMT-CLEAN-010")]
    public void CommentPlacedAboveItsDirectiveStartsALineWhereTheDirectivesSharedOne()
    {
        // Arrange
        const string input = """
                             using B; using C; /** c */
                             using A;

                             class C
                             {
                                 int x;
                             }
                             """;
        const string expected = """
                                using A;

                                using B;

                                /** c */
                                using C;

                                class C
                                {
                                    int x;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Asserts where the comments behind a directive stand once the documentation comments among them moved above it
    /// </summary>
    /// <param name="comments">The text behind the directive</param>
    /// <param name="moved">The comments above the directive as laid out</param>
    /// <param name="kept">The text behind the directive as laid out</param>
    private static void AssertCommentsBehindADirectiveMove(string comments, string moved, string kept)
    {
        var input = $$"""
                      using System.Text;{{comments}}
                      using System.Linq;

                      class C
                      {
                          int x;
                      }
                      """;
        var expected = $$"""
                         using System.Linq;

                         {{moved}}
                         using System.Text;{{kept}}

                         class C
                         {
                             int x;
                         }
                         """;

        AssertRuleResult(input, expected);
    }

    #endregion // Tests
}