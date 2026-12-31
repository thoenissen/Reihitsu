using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.BlankLines;

/// <summary>
/// Full-pipeline tests for the blank lines next to a directive that is neither a conditional nor a region directive,
/// between two members: a directive that switches something for the code below it gets the blank line in front of it,
/// and one that restores it gets the blank line behind it
/// </summary>
[TestClass]
public class SwitchingAndRestoringDirectiveBlankLineTests : FormatterTestsBase
{
    #region Methods

    #region Spec examples

    /// <summary>
    /// Verifies the spec example: between two members, a switching directive gets the blank line in front of it, a
    /// restoring one behind it, and a restoring directive directly above a switching one gets it between the two, while
    /// directives of one kind stay together
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-021")]
    public void BlankLineGoesInFrontOfSwitchingAndBehindRestoringDirectivesBetweenMembers()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                 }
                             #pragma warning disable CA1822
                             #pragma warning disable CA1801
                                 void N()
                                 {
                                 }
                             #pragma warning restore CA1801
                             #pragma warning restore CA1822
                                 void O()
                                 {
                                 }
                             #pragma warning restore CA1822
                             #pragma warning disable CA1801
                                 void P()
                                 {
                                 }
                             #pragma warning disable CA1822
                             #pragma warning restore CA1801
                                 void Q()
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M()
                                    {
                                    }

                                #pragma warning disable CA1822
                                #pragma warning disable CA1801
                                    void N()
                                    {
                                    }
                                #pragma warning restore CA1801
                                #pragma warning restore CA1822

                                    void O()
                                    {
                                    }
                                #pragma warning restore CA1822

                                #pragma warning disable CA1801
                                    void P()
                                    {
                                    }

                                #pragma warning disable CA1822
                                #pragma warning restore CA1801

                                    void Q()
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the spec example: #nullable enable behind a #nullable disable, #line hidden, and #warning are switching
    /// directives, while #nullable restore and #line default are restoring ones
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-021")]
    public void DirectivesOwnWordsDecideItsKind()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                 }
                             #nullable disable
                                 void N()
                                 {
                                 }
                             #nullable enable
                                 void O()
                                 {
                                 }
                             #nullable restore
                                 void P()
                                 {
                                 }
                             #line 200 "Other.cs"
                                 void Q()
                                 {
                                 }
                             #line hidden
                                 void R()
                                 {
                                 }
                             #line default
                                 void S()
                                 {
                                 }
                             #warning T is slow
                                 void T()
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M()
                                    {
                                    }

                                #nullable disable
                                    void N()
                                    {
                                    }

                                #nullable enable
                                    void O()
                                    {
                                    }
                                #nullable restore

                                    void P()
                                    {
                                    }

                                #line 200 "Other.cs"
                                    void Q()
                                    {
                                    }

                                #line hidden
                                    void R()
                                    {
                                    }
                                #line default

                                    void S()
                                    {
                                    }

                                #warning T is slow
                                    void T()
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the spec example: a comment on its own line or an #if directly below a switching directive gives a
    /// blank line on both sides of the directive, below a restoring directive only the one between the two, and a
    /// comment glued to the first token of the member changes nothing
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-021")]
    public void CommentOrIfBelowSwitchingDirectiveGetsBlankLinesOnBothSidesOfTheDirective()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                 }
                             #pragma warning disable CA1822
                                 // about N
                                 void N()
                                 {
                                 }
                             #pragma warning disable CA1822
                                 /// <summary>
                                 /// About O
                                 /// </summary>
                                 void O()
                                 {
                                 }
                             #pragma warning disable CA1822
                             #if !NEVER
                                 void P()
                                 {
                                 }
                             #endif
                             #pragma warning restore CA1822
                                 // about Q
                                 void Q()
                                 {
                                 }
                             #pragma warning disable CA1822
                                 /* r */ void R()
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M()
                                    {
                                    }

                                #pragma warning disable CA1822

                                    // about N
                                    void N()
                                    {
                                    }

                                #pragma warning disable CA1822

                                    /// <summary>
                                    /// About O
                                    /// </summary>
                                    void O()
                                    {
                                    }

                                #pragma warning disable CA1822

                                #if !NEVER
                                    void P()
                                    {
                                    }
                                #endif
                                #pragma warning restore CA1822

                                    // about Q
                                    void Q()
                                    {
                                    }

                                #pragma warning disable CA1822
                                    /* r */ void R()
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the spec example: behind an #endif, a restoring directive stays with the group above it and a switching
    /// one is separated from it, and a comment above the #endif belongs to the group
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-021")]
    public void RestoringDirectiveBehindEndIfStaysWithTheGroup()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                 }
                             #if !NEVER
                                 void N()
                                 {
                                 }
                             #endif
                             #pragma warning restore CA1822
                                 void O()
                                 {
                                 }
                             #if !NEVER
                                 void P()
                                 {
                                 }
                             #endif
                             #pragma warning disable CA1822
                                 void Q()
                                 {
                                 }
                             #if !NEVER
                                 void R()
                                 {
                                 }

                                 // end of the group
                             #endif
                             #pragma warning restore CA1822
                                 void S()
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M()
                                    {
                                    }

                                #if !NEVER
                                    void N()
                                    {
                                    }
                                #endif
                                #pragma warning restore CA1822

                                    void O()
                                    {
                                    }

                                #if !NEVER
                                    void P()
                                    {
                                    }
                                #endif

                                #pragma warning disable CA1822
                                    void Q()
                                    {
                                    }

                                #if !NEVER
                                    void R()
                                    {
                                    }

                                    // end of the group
                                #endif
                                #pragma warning restore CA1822

                                    void S()
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the spec example: behind an #if, a switching directive stays with the member the #if guards, and a
    /// restoring one gets the blank line behind it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-021")]
    public void DirectiveBehindIfIsPlacedByItsKind()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                 }
                             #if !NEVER
                             #pragma warning disable CA1822
                                 void N()
                                 {
                                 }
                             #endif
                             #if !NEVER
                             #pragma warning restore CA1822
                                 void O()
                                 {
                                 }
                             #endif
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M()
                                    {
                                    }

                                #if !NEVER
                                #pragma warning disable CA1822
                                    void N()
                                    {
                                    }
                                #endif

                                #if !NEVER
                                #pragma warning restore CA1822

                                    void O()
                                    {
                                    }
                                #endif
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the spec example: a blank line the author wrote next to a directive is kept, and one on the other side
    /// of the directive does not stand in for the missing one
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-021")]
    public void AuthorsBlankLineOnTheOtherSideDoesNotStandInForTheMissingOne()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                 }

                             #pragma warning disable CA1822
                                 void N()
                                 {
                                 }
                             #pragma warning disable CA1801

                                 void O()
                                 {
                                 }

                             #pragma warning restore CA1801
                                 void P()
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M()
                                    {
                                    }

                                #pragma warning disable CA1822
                                    void N()
                                    {
                                    }

                                #pragma warning disable CA1801

                                    void O()
                                    {
                                    }

                                #pragma warning restore CA1801

                                    void P()
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the spec example: a region directive between a directive and the member keeps its own blank lines, and
    /// the directive gets its blank line as elsewhere
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-021")]
    [Requirement("FMT-BLANK-013")]
    public void DirectivesNextToARegionGetTheirBlankLineAsElsewhere()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                 }
                             #pragma warning disable CA1822
                                 #region R
                                 void N()
                                 {
                                 }
                                 #endregion
                             #pragma warning restore CA1822
                                 void O()
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M()
                                    {
                                    }

                                #pragma warning disable CA1822

                                    #region R

                                    void N()
                                    {
                                    }

                                    #endregion // R

                                #pragma warning restore CA1822

                                    void O()
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the spec example: two fields of one group get no blank line in front of a switching directive or behind
    /// a restoring one
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-022")]
    public void FieldsOfOneGroupGetNoBlankLineAroundADirective()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 private int _a;
                             #pragma warning disable CS0169
                                 private int _b;
                             #pragma warning restore CS0169
                                 private int _c;
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies the spec example: directives inside code the build does not compile get no blank line, neither between
    /// a restoring and a switching one nor between two nested groups
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-021")]
    public void InactiveDirectivesGetNoBlankLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                 }
                             #if NEVER
                             #pragma warning restore CA1822
                             #pragma warning disable CA1801
                                 void N()
                                 {
                                 }
                             #if X
                             #endif
                             #if Y
                             #endif
                             #endif
                                 void O()
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M()
                                    {
                                    }

                                #if NEVER
                                #pragma warning restore CA1822
                                #pragma warning disable CA1801
                                    void N()
                                    {
                                    }
                                #if X
                                #endif
                                #if Y
                                #endif
                                #endif

                                    void O()
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    #endregion // Spec examples

    #region Kinds of directives

    /// <summary>
    /// Verifies that #pragma checksum, #pragma warning enable, an unknown #pragma, a #line span, and #nullable disable
    /// with a target get the blank line in front of them
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-021")]
    public void EveryDirectiveThatDoesNotRestoreIsASwitchingOne()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                 }
                             #pragma checksum "a.cs" "{406EA660-64CF-4C82-B6F0-42D48172A799}" "ab"
                                 void N()
                                 {
                                 }
                             #pragma warning enable CA1822
                                 void O()
                                 {
                                 }
                             #pragma foo bar
                                 void P()
                                 {
                                 }
                             #line (1, 1) - (5, 60) 10 "p.cs"
                                 void Q()
                                 {
                                 }
                             #nullable disable annotations
                                 void R()
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M()
                                    {
                                    }

                                #pragma checksum "a.cs" "{406EA660-64CF-4C82-B6F0-42D48172A799}" "ab"
                                    void N()
                                    {
                                    }

                                #pragma warning enable CA1822
                                    void O()
                                    {
                                    }

                                #pragma foo bar
                                    void P()
                                    {
                                    }

                                #line (1, 1) - (5, 60) 10 "p.cs"
                                    void Q()
                                    {
                                    }

                                #nullable disable annotations
                                    void R()
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a restoring directive gets the blank line behind it without a code, with a target, and with a
    /// comment on its line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-021")]
    public void RestoringDirectiveRestoresWhateverStandsBehindItsWords()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                 }
                             #pragma warning restore
                                 void N()
                                 {
                                 }
                             #pragma warning restore CA1822 // why
                                 void O()
                                 {
                                 }
                             #nullable restore warnings
                                 void P()
                                 {
                                 }
                             #line default // why
                                 void Q()
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M()
                                    {
                                    }
                                #pragma warning restore

                                    void N()
                                    {
                                    }
                                #pragma warning restore CA1822 // why

                                    void O()
                                    {
                                    }
                                #nullable restore warnings

                                    void P()
                                    {
                                    }
                                #line default // why

                                    void Q()
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that of several restoring and switching directives in turn, each restoring one gets the blank line
    /// behind it and none goes between a switching directive and the restoring one below it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-021")]
    public void AlternatingDirectivesAreSeparatedBehindEveryRestoringOne()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                 }
                             #pragma warning restore CA1822
                             #pragma warning disable CA1822
                             #pragma warning restore CA1822
                             #pragma warning disable CA1822
                                 void N()
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M()
                                    {
                                    }
                                #pragma warning restore CA1822

                                #pragma warning disable CA1822
                                #pragma warning restore CA1822

                                #pragma warning disable CA1822
                                    void N()
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    #endregion // Kinds of directives

    #region Comments

    /// <summary>
    /// Verifies that a comment that trails the member in front of the gap is part of that member's line, so the
    /// directive below it is placed as without the comment
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-021")]
    public void CommentBehindTheCodeInFrontChangesNothing()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                 } // m
                             #pragma warning disable CA1822
                                 void N()
                                 {
                                 } // n
                             #pragma warning restore CA1822
                                 void O()
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M()
                                    {
                                    } // m

                                #pragma warning disable CA1822
                                    void N()
                                    {
                                    } // n
                                #pragma warning restore CA1822

                                    void O()
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an ordinary or a documentation comment on the line of the member's first token is part of that
    /// line, so the directive above it is placed as without the comment
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-021")]
    public void CommentOnTheLineOfTheMemberChangesNothing()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                 }
                             #pragma warning disable CA1822
                                 /** n */ void N()
                                 {
                                 }
                             #pragma warning restore CA1822
                                 /** o */ void O()
                                 {
                                 }
                             #pragma warning restore CA1822
                                 /* p */ void P()
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M()
                                    {
                                    }

                                #pragma warning disable CA1822
                                    /** n */ void N()
                                    {
                                    }
                                #pragma warning restore CA1822

                                    /** o */ void O()
                                    {
                                    }
                                #pragma warning restore CA1822

                                    /* p */ void P()
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a delimited comment on its own line below a directive, also a documentation comment or one that
    /// spans two lines, is separated from the directive as a // comment is
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-021")]
    public void DelimitedCommentOnItsOwnLineBelowDirectiveGetsItsBlankLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                 }
                             #pragma warning disable CA1822
                                 /* about N */
                                 void N()
                                 {
                                 }
                             #pragma warning disable CA1822
                                 /** <summary>About O</summary> */
                                 void O()
                                 {
                                 }
                             #pragma warning restore CA1822
                                 /* about
                                    P */
                                 void P()
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M()
                                    {
                                    }

                                #pragma warning disable CA1822

                                    /* about N */
                                    void N()
                                    {
                                    }

                                #pragma warning disable CA1822

                                    /** <summary>About O</summary> */
                                    void O()
                                    {
                                    }
                                #pragma warning restore CA1822

                                    /* about
                                       P */
                                    void P()
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    #endregion // Comments

    #region Conditional groups

    /// <summary>
    /// Verifies that a whole conditional group below a directive is separated from the directive and from the member
    /// behind the group, and that the switching directive above it is separated from the member in front as well
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-021")]
    public void WholeGroupBelowDirectiveIsSeparatedFromIt()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                 }
                             #pragma warning disable CA1822
                             #if NEVER
                                 void X()
                                 {
                                 }
                             #endif
                                 void N()
                                 {
                                 }
                             #pragma warning restore CA1822
                             #if NEVER
                                 void X()
                                 {
                                 }
                             #endif
                                 void O()
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M()
                                    {
                                    }

                                #pragma warning disable CA1822

                                #if NEVER
                                    void X()
                                    {
                                    }
                                #endif

                                    void N()
                                    {
                                    }
                                #pragma warning restore CA1822

                                #if NEVER
                                    void X()
                                    {
                                    }
                                #endif

                                    void O()
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that behind an #endif, every directive up to the last restoring one that directly follows it stays with
    /// the group, and the first switching one gets the blank line in front of it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-021")]
    public void SeveralDirectivesBehindEndIfAreSeparatedByTheirKind()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                 }
                             #if NEVER
                                 void X()
                                 {
                                 }
                             #endif
                             #pragma warning disable CA1822
                             #pragma warning disable CA1801
                                 void N()
                                 {
                                 }
                             #if NEVER
                                 void X()
                                 {
                                 }
                             #endif
                             #pragma warning restore CA1822
                             #pragma warning restore CA1801
                                 void O()
                                 {
                                 }
                             #if NEVER
                                 void X()
                                 {
                                 }
                             #endif
                             #pragma warning restore CA1822
                             #pragma warning disable CA1801
                                 void P()
                                 {
                                 }
                             #if NEVER
                                 void X()
                                 {
                                 }
                             #endif
                             #pragma warning disable CA1822
                             #pragma warning restore CA1801
                                 void Q()
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M()
                                    {
                                    }

                                #if NEVER
                                    void X()
                                    {
                                    }
                                #endif

                                #pragma warning disable CA1822
                                #pragma warning disable CA1801
                                    void N()
                                    {
                                    }

                                #if NEVER
                                    void X()
                                    {
                                    }
                                #endif
                                #pragma warning restore CA1822
                                #pragma warning restore CA1801

                                    void O()
                                    {
                                    }

                                #if NEVER
                                    void X()
                                    {
                                    }
                                #endif
                                #pragma warning restore CA1822

                                #pragma warning disable CA1801
                                    void P()
                                    {
                                    }

                                #if NEVER
                                    void X()
                                    {
                                    }
                                #endif

                                #pragma warning disable CA1822
                                #pragma warning restore CA1801

                                    void Q()
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a switching directive between an #endif and a comment gets a blank line on both sides, and a
    /// restoring one only the one in front of the comment
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-021")]
    public void SwitchingDirectiveBetweenEndIfAndCommentGetsBlankLinesOnBothSides()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                 }
                             #if NEVER
                                 void X()
                                 {
                                 }
                             #endif
                             #pragma warning disable CA1822
                                 // about N
                                 void N()
                                 {
                                 }
                             #if NEVER
                                 void X()
                                 {
                                 }
                             #endif
                             #pragma warning restore CA1822
                                 // about O
                                 void O()
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M()
                                    {
                                    }

                                #if NEVER
                                    void X()
                                    {
                                    }
                                #endif

                                #pragma warning disable CA1822

                                    // about N
                                    void N()
                                    {
                                    }

                                #if NEVER
                                    void X()
                                    {
                                    }
                                #endif
                                #pragma warning restore CA1822

                                    // about O
                                    void O()
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a blank line the author wrote between an #endif and a restoring directive is kept and does not
    /// stand in for the one behind the directive
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-021")]
    public void AuthorsBlankLineBehindEndIfIsKeptAndTheRestoringDirectiveGetsItsOwn()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                 }
                             #if NEVER
                                 void X()
                                 {
                                 }
                             #endif

                             #pragma warning restore CA1822
                                 void N()
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M()
                                    {
                                    }

                                #if NEVER
                                    void X()
                                    {
                                    }
                                #endif

                                #pragma warning restore CA1822

                                    void N()
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that behind an #else, a restoring directive gets the blank line behind it, and a switching one stays
    /// with the member of that branch
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-021")]
    public void DirectiveBehindElseIsPlacedAsBehindIf()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                 }
                             #if NEVER
                                 void N()
                                 {
                                 }
                             #else
                             #pragma warning restore CA1822
                                 void O()
                                 {
                                 }
                             #endif
                             #if NEVER
                                 void P()
                                 {
                                 }
                             #else
                             #pragma warning disable CA1822
                                 void Q()
                                 {
                                 }
                             #endif
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M()
                                    {
                                    }

                                #if NEVER
                                    void N()
                                    {
                                    }
                                #else
                                #pragma warning restore CA1822

                                    void O()
                                    {
                                    }
                                #endif

                                #if NEVER
                                    void P()
                                    {
                                    }
                                #else
                                #pragma warning disable CA1822
                                    void Q()
                                    {
                                    }
                                #endif
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a directive that is the only line of an active conditional group gets no blank line in front of it
    /// or behind it, while the group is separated on both sides
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-021")]
    public void DirectiveAloneInAnActiveGroupGetsNoBlankLineInsideTheGroup()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                 }
                             #if !NEVER
                             #pragma warning disable CA1822
                             #endif
                                 void N()
                                 {
                                 }
                             #if !NEVER
                             #pragma warning restore CA1822
                             #endif
                                 void O()
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M()
                                    {
                                    }

                                #if !NEVER
                                #pragma warning disable CA1822
                                #endif

                                    void N()
                                    {
                                    }

                                #if !NEVER
                                #pragma warning restore CA1822
                                #endif

                                    void O()
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    #endregion // Conditional groups

    #region Other gaps

    /// <summary>
    /// Verifies that a region directive in front of the directive, or behind a restoring one, keeps its own blank
    /// lines, and that the directive is placed by its kind
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-021")]
    [Requirement("FMT-BLANK-013")]
    public void DirectivesInsideAndBehindARegionArePlacedByTheirKind()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                 }
                                 #region A
                             #pragma warning disable CA1822
                                 void N()
                                 {
                                 }
                                 #endregion // A
                             #pragma warning disable CA1822
                                 void O()
                                 {
                                 }
                             #pragma warning restore CA1822
                                 #region B
                                 void P()
                                 {
                                 }
                                 #endregion // B
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M()
                                    {
                                    }

                                    #region A

                                #pragma warning disable CA1822
                                    void N()
                                    {
                                    }

                                    #endregion // A

                                #pragma warning disable CA1822
                                    void O()
                                    {
                                    }
                                #pragma warning restore CA1822

                                    #region B

                                    void P()
                                    {
                                    }

                                    #endregion // B
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that two fields of different groups are two members, so a directive between them gets its blank line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-021")]
    [Requirement("FMT-BLANK-022")]
    public void FieldsOfTwoGroupsAreSeparatedNextToADirective()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 private const int A = 1;
                             #pragma warning disable CS0169
                                 private static int _b;
                             #pragma warning restore CS0169
                                 private int _c;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    private const int A = 1;

                                #pragma warning disable CS0169
                                    private static int _b;
                                #pragma warning restore CS0169

                                    private int _c;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the gap between the last top-level statement and the type behind it, and the one between two
    /// types, get the blank line next to the directive
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-021")]
    public void DeclarationBehindTopLevelStatementsIsSeparatedNextToADirective()
    {
        // Arrange
        const string input = """
                             System.Console.WriteLine();
                             #pragma warning disable CA1822
                             class C;
                             #pragma warning restore CA1822
                             class D;
                             """;
        const string expected = """
                                System.Console.WriteLine();

                                #pragma warning disable CA1822
                                class C;
                                #pragma warning restore CA1822

                                class D;
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the blank lines the author wrote between a member and the directives, and between the directives,
    /// are kept, and only the missing one behind the restoring directive is inserted
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-021")]
    public void AuthorsBlankLinesBetweenDirectivesAreKept()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                 }

                             #pragma warning disable CA1822

                             #pragma warning disable CA1801

                             #pragma warning restore CA1822
                                 void N()
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M()
                                    {
                                    }

                                #pragma warning disable CA1822

                                #pragma warning disable CA1801

                                #pragma warning restore CA1822

                                    void N()
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a directive in front of the first member and one behind the last member stand in no gap between
    /// two members and get no blank line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    public void DirectivesNextToTheBracesOfATypeGetNoBlankLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                             #pragma warning disable CA1822
                                 void M()
                                 {
                                 }
                             #pragma warning restore CA1822
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that two enum members, which are not members of a member list, get no blank line around a directive
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-021")]
    public void EnumMembersGetNoBlankLineAroundADirective()
    {
        // Arrange
        const string input = """
                             enum E
                             {
                                 A,
                             #pragma warning disable CS0618
                                 B,
                             #pragma warning restore CS0618
                                 C
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that the gap between a file attribute list and the type behind it gets the blank line in front of a
    /// switching directive
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-027")]
    public void TypeBehindAFileAttributeListGetsBlankLineInFrontOfASwitchingDirective()
    {
        // Arrange
        const string input = """
                             [assembly: System.CLSCompliant(true)]
                             #pragma warning disable CS0169
                             class C;
                             """;
        const string expected = """
                                [assembly: System.CLSCompliant(true)]

                                #pragma warning disable CS0169
                                class C;
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    #endregion // Other gaps

    #endregion // Methods
}