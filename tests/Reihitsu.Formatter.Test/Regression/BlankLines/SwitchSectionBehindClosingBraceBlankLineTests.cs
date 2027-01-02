using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.BlankLines;

/// <summary>
/// Full-pipeline tests for the blank line in front of a switch section whose section in front ends with a statement
/// whose last token is a closing brace
/// </summary>
[TestClass]
public class SwitchSectionBehindClosingBraceBlankLineTests : FormatterTestsBase
{
    #region Methods

    #region Spec examples

    /// <summary>
    /// Verifies the spec example: the sections behind a section that ends with a block's closing brace, and the section
    /// behind one that ends in break behind its block, are separated, and the switch-case brace phase braces the last
    /// unbraced section too
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-025")]
    [Requirement("FMT-BLANK-004")]
    public void SectionsBehindClosingBraceAreSeparated()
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
                                                 M(2);

                                                 break;
                                             }
                                         case 2:
                                             {
                                                 M(3);
                                             }
                                             break;
                                         case 3:
                                             {
                                                 return;
                                             }
                                         case 4:
                                             return;
                                         default:
                                             {
                                                 M(3);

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
                                                    M(2);

                                                    break;
                                                }

                                            case 2:
                                                {
                                                    M(3);
                                                }
                                                break;

                                            case 3:
                                                {
                                                    return;
                                                }

                                            case 4:
                                                {
                                                    return;
                                                }

                                            default:
                                                {
                                                    M(3);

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
    /// Verifies the spec example: sections that end in return get no blank line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-025")]
    public void SectionsThatEndInReturnGetNoBlankLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int M(int x)
                                 {
                                     switch (x)
                                     {
                                         case 1:
                                             return 1;
                                         case 2:
                                             return 2;
                                         default:
                                             return 0;
                                     }
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    #endregion // Spec examples

    #region Last statement of the section in front

    /// <summary>
    /// Verifies, in a switch the switch-case brace phase leaves unbraced, that a section behind a section ending in an if-
    /// else statement, a try-finally statement, or a while loop is separated, while a section behind one whose last
    /// statement is a goto behind an if statement, or a return, gets no blank line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-025")]
    public void SectionsBehindStatementsEndingWithClosingBraceAreSeparated()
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
                                             if (x > 0)
                                             {
                                                 goto target;
                                             }
                                             else
                                             {
                                                 return;
                                             }
                                         case 2:
                                             try
                                             {
                                                 return;
                                             }
                                             finally
                                             {
                                                 M(0);
                                             }
                                         case 3:
                                             while (true)
                                             {
                                             }
                                         case 4:
                                             if (x > 0)
                                             {
                                                 M(1);
                                             }
                                             goto case 1;
                                         case 5:
                                             target:
                                             return;
                                         default:
                                             return;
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
                                                if (x > 0)
                                                {
                                                    goto target;
                                                }
                                                else
                                                {
                                                    return;
                                                }

                                            case 2:
                                                try
                                                {
                                                    return;
                                                }
                                                finally
                                                {
                                                    M(0);
                                                }

                                            case 3:
                                                while (true)
                                                {
                                                }

                                            case 4:
                                                if (x > 0)
                                                {
                                                    M(1);
                                                }

                                                goto case 1;
                                            case 5:
                                                target:
                                                return;
                                            default:
                                                return;
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a section with several labels behind a section with several labels that ends with a closing brace is
    /// separated
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-025")]
    public void SectionsWithSeveralLabelsAreSeparated()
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
                                         case 2:
                                             {
                                                 return;
                                             }
                                         case 3:
                                         default:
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
                                            case 2:
                                                {
                                                    return;
                                                }

                                            case 3:
                                            default:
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

    #endregion // Last statement of the section in front

    #region Trivia in the gap

    /// <summary>
    /// Verifies that the blank line in front of a section goes behind a comment that trails the closing brace, above a
    /// comment on its own line, and above a comment glued to the case label, and that an existing blank line is kept, not
    /// doubled
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-025")]
    [Requirement("FMT-BLANK-018")]
    public void BlankLineInFrontOfSectionGoesAroundComments()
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
                                             } // one
                                         case 2:
                                             {
                                                 return;
                                             }
                                         // three
                                         case 3:
                                             {
                                                 return;
                                             }
                                         /* four */ case 4:
                                             {
                                                 return;
                                             }

                                         default:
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
                                                } // one

                                            case 2:
                                                {
                                                    return;
                                                }

                                            // three
                                            case 3:
                                                {
                                                    return;
                                                }

                                            /* four */ case 4:
                                                {
                                                    return;
                                                }

                                            default:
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
    /// Verifies that a delimited comment that starts behind the closing brace and spans lines stays there, and the blank
    /// line goes behind it, directly above the case label below the comment
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-025")]
    public void BlankLineInFrontOfSectionGoesBehindMultiLineTrailingComment()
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
                                             } /* a
                                             b */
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
                                                } /* a
                                                b */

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

    #endregion // Trivia in the gap

    #endregion // Methods
}