using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.BlankLines;

/// <summary>
/// Full-pipeline tests for the place of the blank line between two members, behind the using block, behind the head of
/// a file-scoped namespace, and in front of a switch section when the gap holds a preprocessor directive: a conditional
/// directive stays with the code it guards, and any other directive stays with the code it is about
/// </summary>
[TestClass]
public class MemberGapDirectiveBlankLineTests : FormatterTestsBase
{
    #region Methods

    #region Spec examples

    /// <summary>
    /// Verifies the spec example: a conditional group at the end of the using block stays with it, the fields of one group
    /// get no blank line around the directives, an #if in front of a member gets the blank line in front of it, and the
    /// member behind an #endif gets one behind it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-021")]
    [Requirement("FMT-BLANK-022")]
    [Requirement("FMT-BLANK-023")]
    [Requirement("FMT-BLANK-024")]
    public void ConditionalGroupsStayWithTheCodeTheyGuard()
    {
        // Arrange
        const string input = """
                             using System;
                             #if NET
                             using System.Runtime.CompilerServices;
                             #endif
                             namespace N;
                             class C
                             {
                                 private int _a;
                             #if DEBUG
                                 private int _b;
                             #endif
                                 private int _c;
                                 void M()
                                 {
                                 }
                             #if !NET
                                 void N()
                                 {
                                 }
                             #endif
                                 void O()
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                using System;
                                #if NET
                                using System.Runtime.CompilerServices;
                                #endif

                                namespace N;

                                class C
                                {
                                    private int _a;
                                #if DEBUG
                                    private int _b;
                                #endif
                                    private int _c;

                                    void M()
                                    {
                                    }

                                #if !NET
                                    void N()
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
    /// Verifies the spec example: a whole conditional group whose code the build does not compile is separated on both
    /// sides, a comment behind an #if stays with it, and a comment behind an #endif gets the blank line above it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-021")]
    public void DisabledConditionalGroupIsSeparatedOnBothSides()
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
                             #endif
                                 void O()
                                 {
                                 }
                             #if !NEVER
                                 // about P
                                 void P()
                                 {
                                 }
                             #endif
                                 // about Q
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
                                    void N()
                                    {
                                    }
                                #endif

                                    void O()
                                    {
                                    }

                                #if !NEVER
                                    // about P
                                    void P()
                                    {
                                    }
                                #endif

                                    // about Q
                                    void Q()
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a #nullable directive directly above the head of the namespace and a #pragma directive directly
    /// above a member get the blank line in front of them, and that with a comment between a restoring #pragma and the
    /// member the blank line goes behind the directive, above the comment
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-021")]
    [Requirement("FMT-BLANK-023")]
    [Requirement("FMT-BLANK-024")]
    public void SwitchingDirectiveDirectlyAboveCodeGetsTheBlankLineInFrontOfIt()
    {
        // Arrange
        const string input = """
                             using System;
                             #nullable enable
                             namespace N;
                             class C
                             {
                                 void M()
                                 {
                                 }
                             #pragma warning disable CA1822
                                 void N()
                                 {
                                 }
                             #pragma warning restore CA1822
                                 // about O
                                 void O()
                                 {
                                     Console.WriteLine();
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                #nullable enable
                                namespace N;

                                class C
                                {
                                    void M()
                                    {
                                    }

                                #pragma warning disable CA1822
                                    void N()
                                    {
                                    }
                                #pragma warning restore CA1822

                                    // about O
                                    void O()
                                    {
                                        Console.WriteLine();
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a conditional group above a #pragma that stands directly in front of a member gets the blank line
    /// in front of its #if and behind its #endif, while the switching #pragma stays with the member
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-021")]
    public void ConditionalGroupAboveSwitchingDirectiveKeepsItsPlacement()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                 }
                             #if DEBUG
                                 void N()
                                 {
                                 }
                             #endif
                             #pragma warning disable CA1822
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

                                #if DEBUG
                                    void N()
                                    {
                                    }
                                #endif

                                #pragma warning disable CA1822
                                    void O()
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the spec example: conditional groups between switch sections behind a section that ends with a closing
    /// brace get the blank line in front of the #if and behind the #endif, whether the build compiles their code or not
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-025")]
    public void ConditionalGroupsBetweenSwitchSectionsAreSeparated()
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
                             #if NEVER
                                         case 2:
                                             {
                                                 break;
                                             }
                             #endif
                                         case 3:
                                             {
                                                 break;
                                             }
                             #if !NEVER
                                         case 4:
                                             {
                                                 break;
                                             }
                             #endif
                                         default:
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

                                #if NEVER
                                            case 2:
                                                {
                                                    break;
                                                }
                                #endif

                                            case 3:
                                                {
                                                    break;
                                                }

                                #if !NEVER
                                            case 4:
                                                {
                                                    break;
                                                }
                                #endif

                                            default:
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

    /// <summary>
    /// Verifies the spec example: behind the head of a file-scoped namespace the blank line goes directly behind the head,
    /// and the conditional using directive behind it stays with the using block
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-024")]
    [Requirement("FMT-BLANK-023")]
    public void BlankLineBehindNamespaceHeadGoesDirectlyBehindTheHead()
    {
        // Arrange
        const string input = """
                             namespace N;
                             #if NEVER
                             using System.Text;
                             #endif
                             using System;
                             class C
                             {
                                 Action _a;
                             }
                             """;
        const string expected = """
                                namespace N;

                                #if NEVER
                                using System.Text;
                                #endif
                                using System;

                                class C
                                {
                                    Action _a;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    #endregion // Spec examples

    #region Conditional directives

    /// <summary>
    /// Verifies that a disabled member between two members gets the blank line in front of its #if and behind its #endif,
    /// also where a #line directive stands directly above the member behind the #endif
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-021")]
    public void BlankLineGoesInFrontOfIfAndBehindEndIfAroundDisabledMember()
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
                             #endif
                             #line 10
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
                                    void N()
                                    {
                                    }
                                #endif

                                #line 10
                                    void O()
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a #pragma directly behind an #if, in front of the member the #if guards, gets no blank line around it,
    /// while the blank line goes in front of the #if
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-021")]
    public void DirectiveBehindIfStaysWithTheMemberItGuards()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                 }
                             #if !NEVER
                             #pragma warning disable CS0169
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

                                #if !NEVER
                                #pragma warning disable CS0169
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
    /// Verifies that the author's blank line between an #if and the member it guards is kept, and that it does not stand in
    /// for the blank line in front of the #if, which is inserted
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-021")]
    public void AuthorsBlankLineBehindIfDoesNotStandInForTheBlankLineInFrontOfIt()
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
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that no blank line is inserted around an #else, while the conditional group gets the blank line in front of
    /// its #if and behind its #endif
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-021")]
    public void ElseBranchStaysWithItsConditionalGroup()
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
                                 void O()
                                 {
                                 }
                             #endif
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

                                #if NEVER
                                    void N()
                                    {
                                    }
                                #else
                                    void O()
                                    {
                                    }
                                #endif

                                    void P()
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that two conditional groups that follow each other in a gap between members are separated, between the
    /// #endif of the first and the #if of the second
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-021")]
    public void TwoConditionalGroupsInOneGapAreSeparated()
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
                             #endif
                             #if !NEVER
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

                                #if NEVER
                                    void N()
                                    {
                                    }
                                #endif

                                #if !NEVER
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
    /// Verifies that a whole disabled conditional group between a field and a method is placed by its directives alone and
    /// separated on both sides, the formatter not reading the disabled field
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-021")]
    public void DisabledGroupBetweenFieldAndMethodIsSeparatedOnBothSides()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 private int _a;
                             #if NEVER
                                 private int _b;
                             #endif
                                 void M()
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    private int _a;

                                #if NEVER
                                    private int _b;
                                #endif

                                    void M()
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a region directive neither ends nor starts a group: a region between members is framed by the blank
    /// lines of the region rules, and no blank line is doubled
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-013")]
    public void RegionBetweenMembersKeepsTheRegionRules()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                 }
                                 #region R
                                 void N()
                                 {
                                 }
                                 #endregion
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

                                    #region R

                                    void N()
                                    {
                                    }

                                    #endregion // R

                                    void O()
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    #endregion // Conditional directives

    #region Other directives

    /// <summary>
    /// Verifies that behind a using block that ends in a conditional group, with a #nullable directive directly above the
    /// head of a file-scoped namespace, the blank line goes behind the #endif and none between the #nullable directive and
    /// the head
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-023")]
    [Requirement("FMT-BLANK-024")]
    public void EndIfAboveSwitchingDirectiveBehindUsingBlockGetsTheBlankLine()
    {
        // Arrange
        const string input = """
                             using System;
                             #if NET
                             using System.Text;
                             #endif
                             #nullable enable
                             namespace N;
                             class C;
                             """;
        const string expected = """
                                using System;
                                #if NET
                                using System.Text;
                                #endif

                                #nullable enable
                                namespace N;

                                class C;
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a #warning directive between a comment and the member behind it gets no blank line around it, and the
    /// blank line goes above the comment
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-021")]
    public void DirectiveBehindCommentStaysWithTheMember()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                 }
                                 // c
                             #warning w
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

                                    // c
                                #warning w
                                    void N()
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the author's blank line behind a switching directive and in front of a restoring one is kept, and
    /// that the missing one on the other side of each directive is inserted
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-021")]
    public void AuthorsBlankLinesAroundDirectiveDirectlyAboveMemberAreKept()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                 }
                             #pragma warning disable CS0169

                                 void N()
                                 {
                                 }

                             #pragma warning restore CS0169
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

                                #pragma warning disable CS0169

                                    void N()
                                    {
                                    }

                                #pragma warning restore CS0169

                                    void O()
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a switching directive with an #if directly below it gets a blank line on both sides
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-021")]
    public void SwitchingDirectiveFollowedByIfGetsBlankLinesOnBothSides()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                 }
                             #pragma warning disable CS0169
                             #if !NEVER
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

                                #pragma warning disable CS0169

                                #if !NEVER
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
    /// Verifies that a switching directive above a member whose first token has a comment glued to it stands directly
    /// above the member, so the only blank line goes in front of the directive
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-021")]
    public void SwitchingDirectiveAboveGluedCommentGetsTheBlankLineInFrontOfIt()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                 }
                             #pragma warning disable CS0169
                                 /* n */ void N()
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

                                #pragma warning disable CS0169
                                    /* n */ void N()
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a switching directive directly above a switch section behind a section that ends with a closing
    /// brace gets the blank line in front of it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-025")]
    public void SwitchingDirectiveDirectlyAboveSwitchSectionGetsTheBlankLineInFrontOfIt()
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
                                                 return;
                                             }
                             #pragma warning disable CS0162
                                         case 2:
                                             {
                                                 return;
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
                                                    return;
                                                }

                                #pragma warning disable CS0162
                                            case 2:
                                                {
                                                    return;
                                                }
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a #pragma directive that switches something for the type behind the head of a file-scoped
    /// namespace gets the blank line in front of it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-024")]
    public void SwitchingDirectiveDirectlyBehindNamespaceHeadGetsTheBlankLineInFrontOfIt()
    {
        // Arrange
        const string input = """
                             namespace N;
                             #pragma warning disable CS0169
                             class C
                             {
                                 int _a;
                             }
                             """;
        const string expected = """
                                namespace N;

                                #pragma warning disable CS0169
                                class C
                                {
                                    int _a;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that #nullable enable directly behind the head of a file-scoped namespace, directly above the type,
    /// gets the blank line in front of it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-024")]
    public void NullableDirectiveDirectlyBehindNamespaceHeadGetsTheBlankLineInFrontOfIt()
    {
        // Arrange
        const string input = """
                             namespace N;
                             #nullable enable
                             class C;
                             """;
        const string expected = """
                                namespace N;

                                #nullable enable
                                class C;
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that behind the using block a disabled conditional group in front of the first type stays with the
    /// using block, and the only blank line goes behind its #endif
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-023")]
    public void ConditionalGroupAtEndOfUsingBlockBeforeTypeStaysWithTheBlock()
    {
        // Arrange
        const string input = """
                             using System;
                             #if NEVER
                             class D;
                             #endif
                             class C;
                             """;
        const string expected = """
                                using System;
                                #if NEVER
                                class D;
                                #endif

                                class C;
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a switching directive behind an #endif gets the blank line between the two, also with a region
    /// directive and another switching directive between it and the member
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-021")]
    public void SwitchingDirectivesAcrossRegionGetBlankLineBehindEndIf()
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
                             #endif
                             #pragma warning disable CA1822
                                 #region R
                             #pragma warning disable CA1823
                                 void O()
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

                                #if NEVER
                                    void N()
                                    {
                                    }
                                #endif

                                #pragma warning disable CA1822

                                    #region R

                                #pragma warning disable CA1823
                                    void O()
                                    {
                                    }

                                    #endregion // R
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    #endregion // Other directives

    #endregion // Methods
}