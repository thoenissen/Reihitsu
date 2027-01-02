using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.BlankLines;

/// <summary>
/// Full-pipeline tests for directives that are neither conditional nor region directives below a comment on its own
/// line: the comment keeps every one of them together with the code below, down to the next comment, #if, or #endif
/// </summary>
[TestClass]
public class DirectiveBelowCommentBlankLineTests : FormatterTestsBase
{
    #region Methods

    #region Spec examples

    /// <summary>
    /// Verifies the spec example: a comment on its own line above a directive, with nothing but the directive between
    /// it and the member, gets the only blank line above it, and a second comment behind the directive gets its own
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-021")]
    public void DirectiveBetweenCommentAndMemberGetsOnlyTheBlankLineAboveTheComment()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                 }
                                 /// <summary>
                                 /// About N
                                 /// </summary>
                             #pragma warning restore CA1822
                                 void N()
                                 {
                                 }
                                 // about O
                             #pragma warning disable CA1822
                                 void O()
                                 {
                                 }
                                 // about the pragma
                             #pragma warning restore CA1822
                                 // about P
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

                                    /// <summary>
                                    /// About N
                                    /// </summary>
                                #pragma warning restore CA1822
                                    void N()
                                    {
                                    }

                                    // about O
                                #pragma warning disable CA1822
                                    void O()
                                    {
                                    }

                                    // about the pragma
                                #pragma warning restore CA1822

                                    // about P
                                    void P()
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the spec example: below a comment on its own line, also a documentation comment, no blank line goes
    /// between a restoring directive and a switching one, up to the next comment and across a region directive, which
    /// keeps its own blank lines
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-021")]
    [Requirement("FMT-BLANK-013")]
    public void CommentKeepsEveryDirectiveBelowItTogether()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                 }
                                 // about N
                             #pragma warning restore CA1822
                             #pragma warning disable CA1801
                                 void N()
                                 {
                                 }
                                 /// <summary>
                                 /// About O
                                 /// </summary>
                             #pragma warning restore CA1801
                             #pragma warning disable CA1822
                                 void O()
                                 {
                                 }
                                 // about the directives
                             #pragma warning restore CA1822
                             #pragma warning disable CA1801
                                 // about P
                                 void P()
                                 {
                                 }
                                 // about the region
                                 #region R
                             #pragma warning restore CA1801
                             #pragma warning disable CA1822
                                 void Q()
                                 {
                                 }
                                 #endregion
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M()
                                    {
                                    }

                                    // about N
                                #pragma warning restore CA1822
                                #pragma warning disable CA1801
                                    void N()
                                    {
                                    }

                                    /// <summary>
                                    /// About O
                                    /// </summary>
                                #pragma warning restore CA1801
                                #pragma warning disable CA1822
                                    void O()
                                    {
                                    }

                                    // about the directives
                                #pragma warning restore CA1822
                                #pragma warning disable CA1801

                                    // about P
                                    void P()
                                    {
                                    }

                                    // about the region

                                    #region R

                                #pragma warning restore CA1801
                                #pragma warning disable CA1822
                                    void Q()
                                    {
                                    }

                                    #endregion // R
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the spec example: a restoring directive behind an #if still stands below the comment above the #if, an
    /// #if directly below a directive gets its blank line, and behind an #endif a restoring directive is placed as
    /// without the comment
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-021")]
    public void CommentKeepsDirectivesTogetherAcrossIfButNotAcrossEndIf()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                 }
                                 // about N
                             #if !NEVER
                             #pragma warning restore CA1822
                                 void N()
                                 {
                                 }
                             #endif
                                 // about the pragma
                             #pragma warning disable CA1822
                             #if !NEVER
                             #pragma warning restore CA1801
                                 void O()
                                 {
                                 }
                             #endif
                                 // about the group
                             #if NEVER
                                 void P()
                                 {
                                 }
                             #endif
                             #pragma warning restore CA1822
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

                                    // about N
                                #if !NEVER
                                #pragma warning restore CA1822
                                    void N()
                                    {
                                    }
                                #endif

                                    // about the pragma
                                #pragma warning disable CA1822

                                #if !NEVER
                                #pragma warning restore CA1801
                                    void O()
                                    {
                                    }
                                #endif

                                    // about the group
                                #if NEVER
                                    void P()
                                    {
                                    }
                                #endif
                                #pragma warning restore CA1822

                                    void Q()
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the spec example: a comment keeps the directives below it together behind the using block and behind
    /// the head of a file-scoped namespace as well
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-023")]
    [Requirement("FMT-BLANK-024")]
    public void CommentKeepsDirectivesTogetherBehindUsingBlockAndNamespaceHead()
    {
        // Arrange
        const string input = """
                             using System;
                             // about N
                             #pragma warning restore CS0105
                             #pragma warning disable IDE0130
                             namespace N;
                             // about C
                             #pragma warning restore IDE0130
                             #pragma warning disable CS0169
                             class C
                             {
                                 Action _a;
                             }
                             """;
        const string expected = """
                                using System;

                                // about N
                                #pragma warning restore CS0105
                                #pragma warning disable IDE0130
                                namespace N;

                                // about C
                                #pragma warning restore IDE0130
                                #pragma warning disable CS0169
                                class C
                                {
                                    Action _a;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the spec example: a comment keeps the directives below it together in front of a switch section as well
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-025")]
    public void CommentKeepsDirectivesTogetherInFrontOfSwitchSection()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int x)
                                 {
                                     switch (x)
                                     {
                                         case 1:
                                             {
                                                 break;
                                             }
                                         // about 2
                             #pragma warning restore CS0162
                             #pragma warning disable CS0164
                                         case 2:
                                             {
                                                 break;
                                             }
                                     }
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int x)
                                    {
                                        switch (x)
                                        {
                                            case 1:
                                                {
                                                    break;
                                                }

                                            // about 2
                                #pragma warning restore CS0162
                                #pragma warning disable CS0164
                                            case 2:
                                                {
                                                    break;
                                                }
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    #endregion // Spec examples

    #region Sequences of directives

    /// <summary>
    /// Verifies that a delimited comment on its own line above a directive, also a documentation comment or one that
    /// spans two lines, keeps the directive with the member as a // comment does
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-021")]
    public void DelimitedCommentAboveDirectiveGetsTheOnlyBlankLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                 }
                                 /* about N */
                             #pragma warning restore CA1822
                                 void N()
                                 {
                                 }
                                 /* about
                                    O */
                             #pragma warning restore CA1822
                                 void O()
                                 {
                                 }
                                 /** <summary>About P</summary> */
                             #pragma warning disable CA1822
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

                                    /* about N */
                                #pragma warning restore CA1822
                                    void N()
                                    {
                                    }

                                    /* about
                                       O */
                                #pragma warning restore CA1822
                                    void O()
                                    {
                                    }

                                    /** <summary>About P</summary> */
                                #pragma warning disable CA1822
                                    void P()
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that two directives of one kind, a switching one above a restoring one, and a restoring one between two
    /// switching ones stay together below a comment
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-021")]
    public void SeveralDirectivesBelowCommentStayTogetherInEveryOrder()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                 }
                                 // about N
                             #pragma warning disable CA1822
                             #pragma warning disable CA1801
                                 void N()
                                 {
                                 }
                                 // about O
                             #pragma warning restore CA1822
                             #pragma warning restore CA1801
                                 void O()
                                 {
                                 }
                                 // about P
                             #pragma warning disable CA1822
                             #pragma warning restore CA1801
                                 void P()
                                 {
                                 }
                                 // about Q
                             #pragma warning disable CA1822
                             #pragma warning restore CA1801
                             #nullable enable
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

                                    // about N
                                #pragma warning disable CA1822
                                #pragma warning disable CA1801
                                    void N()
                                    {
                                    }

                                    // about O
                                #pragma warning restore CA1822
                                #pragma warning restore CA1801
                                    void O()
                                    {
                                    }

                                    // about P
                                #pragma warning disable CA1822
                                #pragma warning restore CA1801
                                    void P()
                                    {
                                    }

                                    // about Q
                                #pragma warning disable CA1822
                                #pragma warning restore CA1801
                                #nullable enable
                                    void Q()
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a directive between two comments stays with the first one, and the second one gets its blank line,
    /// whichever kind the directive is
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-021")]
    public void DirectiveBetweenTwoCommentsGetsTheBlankLineAboveTheSecondComment()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                 }
                                 // about the pragma
                             #pragma warning disable CA1822
                                 // about N
                                 void N()
                                 {
                                 }
                                 // about the pragma
                             #pragma warning restore CA1822
                                 /// <summary>
                                 /// About O
                                 /// </summary>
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

                                    // about the pragma
                                #pragma warning disable CA1822

                                    // about N
                                    void N()
                                    {
                                    }

                                    // about the pragma
                                #pragma warning restore CA1822

                                    /// <summary>
                                    /// About O
                                    /// </summary>
                                    void O()
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an #if directly below a restoring directive below a comment gets its blank line, and the switching
    /// directive behind the #if gets none
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-021")]
    public void IfBelowRestoringDirectiveBelowCommentGetsItsBlankLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                 }
                                 // about the pragma
                             #pragma warning restore CA1822
                             #if !NEVER
                             #pragma warning disable CA1822
                                 void N()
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

                                    // about the pragma
                                #pragma warning restore CA1822

                                #if !NEVER
                                #pragma warning disable CA1822
                                    void N()
                                    {
                                    }
                                #endif
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that behind a whole conditional group below a comment and a directive, a restoring directive gets the
    /// blank line behind it as behind any #endif
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-021")]
    public void WholeGroupEndsWhatTheCommentKeepsTogether()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                 }
                                 // about the pragma
                             #pragma warning disable CA1822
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

                                    // about the pragma
                                #pragma warning disable CA1822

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
    /// Verifies that a restoring directive behind an #else whose #if stands below a comment gets no blank line, because
    /// no #endif stands between the comment and the directive
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-021")]
    public void CommentKeepsDirectiveBehindElseWithTheMember()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                 }
                                 // about both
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
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M()
                                    {
                                    }

                                    // about both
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
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a blank line the author wrote between a comment and a restoring directive is kept, and the
    /// directive still stands below the comment, so it gets no blank line behind it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-021")]
    public void AuthorsBlankLineBelowCommentDoesNotSeparateTheDirectiveFromIt()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                 }
                                 // about the file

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

                                    // about the file

                                #pragma warning restore CA1822
                                    void N()
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    #endregion // Sequences of directives

    #endregion // Methods
}