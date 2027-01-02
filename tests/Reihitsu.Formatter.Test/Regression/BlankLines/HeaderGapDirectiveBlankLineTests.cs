using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.BlankLines;

/// <summary>
/// Full-pipeline tests for the blank lines next to a directive that is neither a conditional nor a region directive
/// behind the using block and behind the head of a file-scoped namespace: the gap gets one at each place where the gap
/// between two members gets one, apart from a whole conditional group that stays in one piece with the using block or
/// with the code behind the head
/// </summary>
[TestClass]
public class HeaderGapDirectiveBlankLineTests : FormatterTestsBase
{
    #region Methods

    #region Spec examples

    /// <summary>
    /// Verifies the spec example: behind the using block, a switching directive gets the blank line in front of it, and
    /// behind the head, a restoring one gets it behind it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-023")]
    [Requirement("FMT-BLANK-024")]
    public void SwitchingDirectiveBehindUsingBlockAndRestoringOneBehindHeadArePlacedByTheirKind()
    {
        // Arrange
        const string input = """
                             using System;
                             #pragma warning disable IDE0130
                             namespace N;
                             #pragma warning restore IDE0130
                             class C
                             {
                                 Action _a;
                             }
                             """;
        const string expected = """
                                using System;

                                #pragma warning disable IDE0130
                                namespace N;
                                #pragma warning restore IDE0130

                                class C
                                {
                                    Action _a;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the spec example: behind the using block, a restoring directive gets the blank line behind it, and
    /// behind the head, a switching one gets it in front of it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-023")]
    [Requirement("FMT-BLANK-024")]
    public void RestoringDirectiveBehindUsingBlockAndSwitchingOneBehindHeadArePlacedByTheirKind()
    {
        // Arrange
        const string input = """
                             using System;
                             #nullable restore
                             namespace N;
                             #nullable enable
                             class C
                             {
                                 Action _a;
                             }
                             """;
        const string expected = """
                                using System;
                                #nullable restore

                                namespace N;

                                #nullable enable
                                class C
                                {
                                    Action _a;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the spec example: a directive in front of a whole conditional group at the end of the using block stays
    /// with the block, and one behind the group that follows the head stays with the code behind it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-023")]
    [Requirement("FMT-BLANK-024")]
    public void RestoringDirectiveNextToWholeGroupStaysWithTheGroup()
    {
        // Arrange
        const string input = """
                             using System;
                             #pragma warning restore CS0105
                             #if NEVER
                             using System.Text;
                             #endif
                             namespace N;
                             #if NEVER
                             using System.Text;
                             #endif
                             #pragma warning restore CS0105
                             using System.Linq;
                             class C
                             {
                                 Action _a;
                             }
                             """;
        const string expected = """
                                using System;
                                #pragma warning restore CS0105
                                #if NEVER
                                using System.Text;
                                #endif

                                namespace N;

                                #if NEVER
                                using System.Text;
                                #endif
                                #pragma warning restore CS0105
                                using System.Linq;

                                class C
                                {
                                    Action _a;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the spec example: a comment directly behind the last using directive gets the blank line above it, although a
    /// whole conditional group stands below it, and the directive and the group stay with the comment
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-011")]
    [Requirement("FMT-BLANK-023")]
    [Requirement("FMT-BLANK-024")]
    public void CommentDirectlyBehindUsingBlockGetsBlankLineAboveItInFrontOfWholeGroup()
    {
        // Arrange
        const string input = """
                             using System;
                             // about Text
                             #pragma warning disable CS0105
                             #if NET
                             using System.Text;
                             #endif
                             namespace N;
                             class C
                             {
                                 Action _a;
                             }
                             """;
        const string expected = """
                                using System;

                                // about Text
                                #pragma warning disable CS0105
                                #if NET
                                using System.Text;
                                #endif

                                namespace N;

                                class C
                                {
                                    Action _a;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the spec example: a switching directive in front of the group at the end of the using block stays with
    /// it, and the restoring directive behind the group ends it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-023")]
    [Requirement("FMT-BLANK-024")]
    public void DirectivesOnBothSidesOfGroupAtEndOfUsingBlockStayWithTheBlock()
    {
        // Arrange
        const string input = """
                             using System;
                             #pragma warning disable CS0105
                             #if NET
                             using System.Text;
                             #endif
                             #pragma warning restore CS0105
                             namespace N;
                             class C
                             {
                                 Action _a;
                             }
                             """;
        const string expected = """
                                using System;
                                #pragma warning disable CS0105
                                #if NET
                                using System.Text;
                                #endif
                                #pragma warning restore CS0105

                                namespace N;

                                class C
                                {
                                    Action _a;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the spec example: a comment directly below a directive next to such a group gets no blank line either
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-023")]
    [Requirement("FMT-BLANK-024")]
    public void CommentBelowDirectiveNextToWholeGroupGetsNoBlankLine()
    {
        // Arrange
        const string input = """
                             using System;
                             #pragma warning disable CS0105
                             // about the import
                             #if NET
                             using System.Text;
                             #endif
                             namespace N;
                             #if NET
                             using System.Text;
                             #endif
                             #pragma warning disable CA1822
                             /// <summary>
                             /// About C
                             /// </summary>
                             class C
                             {
                                 Action _a;
                             }
                             """;
        const string expected = """
                                using System;
                                #pragma warning disable CS0105
                                // about the import
                                #if NET
                                using System.Text;
                                #endif

                                namespace N;

                                #if NET
                                using System.Text;
                                #endif
                                #pragma warning disable CA1822
                                /// <summary>
                                /// About C
                                /// </summary>
                                class C
                                {
                                    Action _a;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the spec example: a switching directive behind the group at the end of the using block, and one
    /// directly behind the head in front of a group, are placed as elsewhere
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-023")]
    [Requirement("FMT-BLANK-024")]
    public void DirectiveOnTheOuterSideOfWholeGroupIsPlacedAsElsewhere()
    {
        // Arrange
        const string input = """
                             using System;
                             #if NET
                             using System.Text;
                             #endif
                             #pragma warning disable IDE0130
                             // about N
                             namespace N;
                             #pragma warning disable CS0105
                             #if NET
                             using System.Text;
                             #endif
                             using System.Linq;
                             class C
                             {
                                 Action _a;
                             }
                             """;
        const string expected = """
                                using System;
                                #if NET
                                using System.Text;
                                #endif

                                #pragma warning disable IDE0130

                                // about N
                                namespace N;

                                #pragma warning disable CS0105

                                #if NET
                                using System.Text;
                                #endif
                                using System.Linq;

                                class C
                                {
                                    Action _a;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the spec example: a group is whole whatever stands between its #if and its #endif, so behind the head
    /// no blank line goes inside or below it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-024")]
    public void ActiveGroupWithoutCodeBehindHeadStaysInOnePieceWithTheCode()
    {
        // Arrange
        const string input = """
                             namespace N;
                             #if !NEVER
                             #pragma warning disable CS0169
                             // about the group
                             #endif
                             #pragma warning restore CS0169
                             class C
                             {
                                 int _a;
                             }
                             """;
        const string expected = """
                                namespace N;

                                #if !NEVER
                                #pragma warning disable CS0169
                                // about the group
                                #endif
                                #pragma warning restore CS0169
                                class C
                                {
                                    int _a;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the spec example: an #endif whose #if stands in front of the head closes no whole group of the gap, so
    /// the restoring directive behind it is placed as elsewhere
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-024")]
    public void RestoringDirectiveBehindEndIfWhoseIfStandsInFrontOfTheHeadGetsBlankLineBehindIt()
    {
        // Arrange
        const string input = """
                             #if NEVER
                             namespace A;
                             #else
                             namespace N;
                             #endif
                             #pragma warning restore IDE0130
                             class C
                             {
                                 int _a;
                             }
                             """;
        const string expected = """
                                #if NEVER
                                namespace A;
                                #else
                                namespace N;
                                #endif
                                #pragma warning restore IDE0130

                                class C
                                {
                                    int _a;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the spec example: behind the head, a documentation comment below a switching directive gets its blank
    /// line also when a comment stands above the directive
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-024")]
    public void DocumentationCommentBelowDirectiveBelowCommentBehindHeadGetsBlankLine()
    {
        // Arrange
        const string input = """
                             namespace N;
                             // The entry point of the tool
                             #pragma warning disable CA1822
                             /// <summary>
                             /// About C
                             /// </summary>
                             class C
                             {
                                 int _a;
                             }
                             """;
        const string expected = """
                                namespace N;

                                // The entry point of the tool
                                #pragma warning disable CA1822

                                /// <summary>
                                /// About C
                                /// </summary>
                                class C
                                {
                                    int _a;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the spec example: behind the head, a comment below a restoring directive gets its blank line also when
    /// a comment stands above the directive
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-024")]
    public void CommentBelowRestoringDirectiveBelowCommentBehindHeadGetsBlankLine()
    {
        // Arrange
        const string input = """
                             namespace N;
                             // The entry point of the tool
                             #pragma warning restore CA1822
                             // about C
                             class C
                             {
                                 int _a;
                             }
                             """;
        const string expected = """
                                namespace N;

                                // The entry point of the tool
                                #pragma warning restore CA1822

                                // about C
                                class C
                                {
                                    int _a;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the spec example: behind the head, an #if below a directive gets its blank line also when a comment
    /// stands above the directive
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-024")]
    public void IfBelowDirectiveBelowCommentBehindHeadGetsBlankLine()
    {
        // Arrange
        const string input = """
                             namespace N;
                             // The entry point of the tool
                             #pragma warning disable CA1822
                             #if !NEVER
                             class C
                             {
                                 int _a;
                             }
                             #endif
                             """;
        const string expected = """
                                namespace N;

                                // The entry point of the tool
                                #pragma warning disable CA1822

                                #if !NEVER
                                class C
                                {
                                    int _a;
                                }
                                #endif
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the spec example: behind the using block, the comment above a directive and the one below it get a
    /// blank line each, and with nothing between the directive and the code only the one above the comment is inserted
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-023")]
    [Requirement("FMT-BLANK-024")]
    public void CommentsAroundDirectiveBehindUsingBlockGetABlankLineEach()
    {
        // Arrange
        const string input = """
                             using System;
                             // The namespace of the tool
                             #pragma warning disable IDE0130
                             // about N
                             namespace N;
                             // The entry point of the tool
                             #pragma warning disable CA1822
                             class C
                             {
                                 Action _a;
                             }
                             """;
        const string expected = """
                                using System;

                                // The namespace of the tool
                                #pragma warning disable IDE0130

                                // about N
                                namespace N;

                                // The entry point of the tool
                                #pragma warning disable CA1822
                                class C
                                {
                                    Action _a;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the spec example: a comment below a switching directive behind the using block, and an #if below one
    /// behind the head, give a blank line on both sides of the directive
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-023")]
    [Requirement("FMT-BLANK-024")]
    public void CommentOrIfBelowSwitchingDirectiveBehindHeaderGetsBlankLinesOnBothSides()
    {
        // Arrange
        const string input = """
                             using System;
                             #pragma warning disable IDE0130
                             // about N
                             namespace N;
                             #pragma warning disable CS0169
                             #if !NEVER
                             class C
                             {
                                 Action _a;
                             }
                             #endif
                             """;
        const string expected = """
                                using System;

                                #pragma warning disable IDE0130

                                // about N
                                namespace N;

                                #pragma warning disable CS0169

                                #if !NEVER
                                class C
                                {
                                    Action _a;
                                }
                                #endif
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    #endregion // Spec examples

    #region Placement as between two members

    /// <summary>
    /// Verifies that a restoring directive directly above a switching one gets the blank line between the two in both
    /// gaps
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-023")]
    [Requirement("FMT-BLANK-024")]
    public void RestoringDirectiveIsSeparatedFromSwitchingDirectiveBelowIt()
    {
        // Arrange
        const string input = """
                             using System;
                             #pragma warning restore CS0105
                             #nullable enable
                             namespace N;
                             #nullable restore
                             #pragma warning disable CS0105
                             class C;
                             """;
        const string expected = """
                                using System;
                                #pragma warning restore CS0105

                                #nullable enable
                                namespace N;
                                #nullable restore

                                #pragma warning disable CS0105
                                class C;
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a switching directive directly above a restoring one gets the blank lines around the two in both
    /// gaps
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-023")]
    [Requirement("FMT-BLANK-024")]
    public void SwitchingDirectiveStaysWithRestoringDirectiveBelowIt()
    {
        // Arrange
        const string input = """
                             using System;
                             #pragma warning disable CS0105
                             #nullable restore
                             namespace N;
                             #pragma warning disable CS0105
                             #nullable restore
                             class C;
                             """;
        const string expected = """
                                using System;

                                #pragma warning disable CS0105
                                #nullable restore

                                namespace N;

                                #pragma warning disable CS0105
                                #nullable restore

                                class C;
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a comment below a restoring directive behind the using block, and an #if below one behind the
    /// head, get the only blank line of the gap
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-023")]
    [Requirement("FMT-BLANK-024")]
    public void CommentOrIfBelowRestoringDirectiveGetsTheOnlyBlankLine()
    {
        // Arrange
        const string input = """
                             using System;
                             #pragma warning restore CS0105
                             // about N
                             namespace N;
                             #pragma warning restore CS0105
                             #if !NEVER
                             class C;
                             #endif
                             """;
        const string expected = """
                                using System;
                                #pragma warning restore CS0105

                                // about N
                                namespace N;
                                #pragma warning restore CS0105

                                #if !NEVER
                                class C;
                                #endif
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an #if below a switching directive behind the using block, and a comment below one behind the
    /// head, give a blank line on both sides of the directive
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-023")]
    [Requirement("FMT-BLANK-024")]
    public void IfBehindUsingBlockAndCommentBehindHeadBelowSwitchingDirectiveGetBlankLines()
    {
        // Arrange
        const string input = """
                             using System;
                             #pragma warning disable CS0105
                             #if !NEVER
                             namespace N;
                             #pragma warning disable CS0105
                             // about C
                             class C;
                             #endif
                             """;
        const string expected = """
                                using System;

                                #pragma warning disable CS0105

                                #if !NEVER
                                namespace N;

                                #pragma warning disable CS0105

                                // about C
                                class C;
                                #endif
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that behind an #if whose #endif stands below the code, a restoring directive gets the blank line behind
    /// it in both gaps, and the #if the one in front of it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-023")]
    [Requirement("FMT-BLANK-024")]
    public void RestoringDirectiveBehindOpenIfGetsBlankLineBehindIt()
    {
        // Arrange
        const string input = """
                             using System;
                             #if !NEVER
                             #pragma warning restore CS0105
                             namespace N;
                             #if !NEVER
                             #pragma warning restore CS0105
                             class C;
                             #endif
                             #endif
                             """;
        const string expected = """
                                using System;

                                #if !NEVER
                                #pragma warning restore CS0105

                                namespace N;

                                #if !NEVER
                                #pragma warning restore CS0105

                                class C;
                                #endif
                                #endif
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that behind an #if whose #endif stands below the code, a switching directive gets no blank line in both
    /// gaps, and the #if the one in front of it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-023")]
    [Requirement("FMT-BLANK-024")]
    public void SwitchingDirectiveBehindOpenIfStaysWithTheCode()
    {
        // Arrange
        const string input = """
                             using System;
                             #if !NEVER
                             #pragma warning disable CS0105
                             namespace N;
                             #if !NEVER
                             #pragma warning disable CS0105
                             class C;
                             #endif
                             #endif
                             """;
        const string expected = """
                                using System;

                                #if !NEVER
                                #pragma warning disable CS0105
                                namespace N;

                                #if !NEVER
                                #pragma warning disable CS0105
                                class C;
                                #endif
                                #endif
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a blank line the author wrote behind a switching directive or in front of a restoring one is kept
    /// and does not stand in for the missing one in both gaps
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-023")]
    [Requirement("FMT-BLANK-024")]
    public void AuthorsBlankLineOnTheOtherSideDoesNotStandInForTheMissingOne()
    {
        // Arrange
        const string input = """
                             using System;
                             #pragma warning disable CS0105

                             namespace N;

                             #pragma warning restore CS0105
                             class C;
                             """;
        const string expected = """
                                using System;

                                #pragma warning disable CS0105

                                namespace N;

                                #pragma warning restore CS0105

                                class C;
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that behind the head, a switching directive behind an #endif whose #if stands in front of the head gets
    /// the blank line between the #endif and the directive
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-024")]
    public void SwitchingDirectiveBehindEndIfWhoseIfStandsInFrontOfTheHeadGetsBlankLineInFrontOfIt()
    {
        // Arrange
        const string input = """
                             #if NEVER
                             namespace A;
                             #else
                             namespace N;
                             #endif
                             #pragma warning disable CS0105
                             class C;
                             """;
        const string expected = """
                                #if NEVER
                                namespace A;
                                #else
                                namespace N;
                                #endif

                                #pragma warning disable CS0105
                                class C;
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    #endregion // Placement as between two members

    #region Whole conditional groups

    /// <summary>
    /// Verifies that a restoring directive behind the group at the end of the using block stays with the group, and the
    /// comment below it gets the only blank line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-023")]
    [Requirement("FMT-BLANK-024")]
    public void CommentBelowRestoringDirectiveBehindGroupAtEndOfUsingBlockGetsTheOnlyBlankLine()
    {
        // Arrange
        const string input = """
                             using System;
                             #if NEVER
                             using System.Text;
                             #endif
                             #pragma warning restore CS0105
                             // about N
                             namespace N;
                             class C;
                             """;
        const string expected = """
                                using System;
                                #if NEVER
                                using System.Text;
                                #endif
                                #pragma warning restore CS0105

                                // about N
                                namespace N;

                                class C;
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a restoring directive between the head and a whole conditional group stays with the head, and the
    /// blank line goes between the directive and the group
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-024")]
    public void RestoringDirectiveBetweenHeadAndWholeGroupGetsBlankLineBehindIt()
    {
        // Arrange
        const string input = """
                             namespace N;
                             #pragma warning restore CS0105
                             #if NEVER
                             using System.Text;
                             #endif
                             using System;
                             class C;
                             """;
        const string expected = """
                                namespace N;
                                #pragma warning restore CS0105

                                #if NEVER
                                using System.Text;
                                #endif
                                using System;

                                class C;
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that behind the head, a comment above a directive and the whole conditional group below the directive
    /// get a blank line each
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-024")]
    public void IfOfWholeGroupBelowDirectiveBelowCommentBehindHeadGetsBlankLine()
    {
        // Arrange
        const string input = """
                             namespace N;
                             // about the pragma
                             #pragma warning disable CS0105
                             #if NEVER
                             using System.Text;
                             #endif
                             using System;
                             class C;
                             """;
        const string expected = """
                                namespace N;

                                // about the pragma
                                #pragma warning disable CS0105

                                #if NEVER
                                using System.Text;
                                #endif
                                using System;

                                class C;
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that behind the head, everything below a whole conditional group stays with the code behind it, also
    /// with a comment above the group, so the only blank line goes directly behind the head
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-024")]
    public void DirectiveAndCommentBelowWholeGroupBelowCommentStayTogetherBehindHead()
    {
        // Arrange
        const string input = """
                             namespace N;
                             // about the group
                             #if NEVER
                             using System.Text;
                             #endif
                             #pragma warning disable CS0105
                             // about C
                             class C;
                             """;
        const string expected = """
                                namespace N;

                                // about the group
                                #if NEVER
                                using System.Text;
                                #endif
                                #pragma warning disable CS0105
                                // about C
                                class C;
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an active group that holds only a directive and a comment stays with the using block in one piece,
    /// without a blank line inside it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-023")]
    [Requirement("FMT-BLANK-024")]
    public void ActiveGroupWithoutCodeAtEndOfUsingBlockStaysInOnePiece()
    {
        // Arrange
        const string input = """
                             using System;
                             #if !NEVER
                             #pragma warning disable CS0105
                             // about the group
                             #endif
                             namespace N;
                             class C;
                             """;
        const string expected = """
                                using System;
                                #if !NEVER
                                #pragma warning disable CS0105
                                // about the group
                                #endif

                                namespace N;

                                class C;
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that two whole conditional groups in a row, also with a directive between them, get no blank line
    /// between them behind the using block and behind the head
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-023")]
    [Requirement("FMT-BLANK-024")]
    public void TwoWholeGroupsStayTogether()
    {
        // Arrange
        const string input = """
                             using System;
                             #if NEVER
                             using System.Text;
                             #endif
                             #if NEVER
                             using System.Linq;
                             #endif
                             namespace N;
                             #if NEVER
                             using System.Text;
                             #endif
                             #pragma warning restore CS0105
                             #if NEVER
                             using System.Linq;
                             #endif
                             using System.IO;
                             class C;
                             """;
        const string expected = """
                                using System;
                                #if NEVER
                                using System.Text;
                                #endif
                                #if NEVER
                                using System.Linq;
                                #endif

                                namespace N;

                                #if NEVER
                                using System.Text;
                                #endif
                                #pragma warning restore CS0105
                                #if NEVER
                                using System.Linq;
                                #endif
                                using System.IO;

                                class C;
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a directive between two whole conditional groups at the end of the using block stays with the
    /// block, whichever kind it is, and the blank line goes behind the last #endif
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-023")]
    public void DirectiveBetweenTwoWholeGroupsAtEndOfUsingBlockStaysWithTheBlock()
    {
        // Arrange
        const string input = """
                             using System;
                             #if NEVER
                             using System.Text;
                             #endif
                             #pragma warning restore CS0105
                             #pragma warning disable CS0105
                             #if NEVER
                             using System.Linq;
                             #endif
                             class C;
                             """;
        const string expected = """
                                using System;
                                #if NEVER
                                using System.Text;
                                #endif
                                #pragma warning restore CS0105
                                #pragma warning disable CS0105
                                #if NEVER
                                using System.Linq;
                                #endif

                                class C;
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    #endregion // Whole conditional groups

    #endregion // Methods
}