using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.BlankLines;

/// <summary>
/// Full-pipeline tests for the blank lines next to a directive that is neither a conditional nor a region directive in
/// front of a switch section: behind a section that ends with a closing brace, the directive is placed as between two
/// members
/// </summary>
[TestClass]
public class SwitchSectionDirectiveBlankLineTests : FormatterTestsBase
{
    #region Methods

    #region Spec examples

    /// <summary>
    /// Verifies the spec example: behind a section that ends with a closing brace, a switching directive gets the blank
    /// line in front of it and a restoring one behind it, while the section behind a break without braces gets none
    /// next to the directive
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-025")]
    [Requirement("FMT-BLANK-006")]
    public void BlankLineGoesInFrontOfSwitchingAndBehindRestoringDirectivesBetweenSections()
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
                             #pragma warning disable CS0162
                                         case 2:
                                             {
                                                 break;
                                             }
                             #pragma warning restore CS0162
                                         case 3:
                                             x++;
                                             break;
                             #pragma warning disable CS0162
                                         default:
                                             break;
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

                                #pragma warning disable CS0162
                                            case 2:
                                                {
                                                    break;
                                                }
                                #pragma warning restore CS0162

                                            case 3:
                                                x++;
                                                break;
                                #pragma warning disable CS0162
                                            default:
                                                break;
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    #endregion // Spec examples

    #region Placement as between two members

    /// <summary>
    /// Verifies that behind a section that ends with a closing brace, a comment or an #if below a switching directive
    /// gives a blank line on both sides of it, a restoring directive behind an #endif stays with the group, and one
    /// below a comment stays with the section below
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-025")]
    public void CommentsAndGroupsNextToDirectivesBetweenSectionsArePlacedAsBetweenMembers()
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
                             #pragma warning disable CA1822
                                         // about 2
                                         case 2:
                                             {
                                                 break;
                                             }
                             #pragma warning disable CA1822
                             #if !NEVER
                                         case 3:
                                             {
                                                 break;
                                             }
                             #endif
                             #pragma warning restore CA1822
                                         case 4:
                                             {
                                                 break;
                                             }
                                         // about 5
                             #pragma warning restore CA1822
                                         case 5:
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

                                #pragma warning disable CA1822

                                            // about 2
                                            case 2:
                                                {
                                                    break;
                                                }

                                #pragma warning disable CA1822

                                #if !NEVER
                                            case 3:
                                                {
                                                    break;
                                                }
                                #endif
                                #pragma warning restore CA1822

                                            case 4:
                                                {
                                                    break;
                                                }

                                            // about 5
                                #pragma warning restore CA1822
                                            case 5:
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
    /// Verifies that behind a section that ends with a closing brace, a restoring directive directly above a switching
    /// one gets the blank line between the two
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-025")]
    public void RestoringDirectiveIsSeparatedFromSwitchingDirectiveBetweenSections()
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
                             #pragma warning restore CA1822
                             #pragma warning disable CS0162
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
                                #pragma warning restore CA1822

                                #pragma warning disable CS0162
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

    #endregion // Placement as between two members

    #endregion // Methods
}