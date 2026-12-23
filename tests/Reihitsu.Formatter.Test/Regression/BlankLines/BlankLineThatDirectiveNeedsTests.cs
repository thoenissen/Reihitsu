using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.BlankLines;

/// <summary>
/// Full-pipeline tests for the blank line below a line that a <c>///</c> comment behind an ordinary delimited comment ends: a
/// directive below it does not compile without the blank line, so the line stays in front of further trivia and goes only
/// directly in front of a token
/// </summary>
[TestClass]
public class BlankLineThatDirectiveNeedsTests : FormatterTestsBase
{
    #region Tests

    /// <summary>
    /// Verifies that the blank line in front of a conditional directive stays below comments behind an opening brace and below
    /// comments on a line of their own
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-007")]
    [Requirement("FMT-BLANK-010")]
    [Requirement("SHARED-BLANK-011")]
    public void BlankLineInFrontOfConditionalDirectiveStays()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int a)
                                 { /** a */ /* b */ /// c

                             #if NEVER
                                     a--;
                             #endif
                                 }

                                 void N(int a)
                                 {
                                     a++;

                                     /* b */ /// c

                             #if NEVER
                                     a--;
                             #endif
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that one blank line stays below the comments behind an opening brace when a directive or a comment follows it,
    /// whether the input holds one or two
    /// </summary>
    /// <param name="comment">Text behind the opening brace</param>
    /// <param name="content">Lines below the blank line</param>
    [TestMethod]
    [DataRow("/** a\n         b */ /* c */ /// d", "#pragma warning disable CS0168")]
    [DataRow("/** a */ /* b\n         c */ /// d", "#pragma warning disable CS0168")]
    [DataRow("/** a */ /* b */ /** c */ /// d", "#pragma warning disable CS0168")]
    [DataRow("/** a */ /* b */ /// c", "#nullable enable")]
    [DataRow("/** a */ /* b */ /// c", "        // d")]
    [DataRow("/** a */ /* b */ /// c", "        /// d")]
    [DataRow("/** a */ /* b */ /// c", "        /* d */")]
    [DataRow("/** a */ /* b */ /// c", "        /** d */")]
    [Requirement("FMT-BLANK-007")]
    [Requirement("SHARED-BLANK-011")]
    public void BlankLineBelowCommentsBehindBraceStaysInFrontOfTrivia(string comment, string content)
    {
        // Arrange
        var expected = $$"""
                         class C
                         {
                             void M(int a)
                             { {{comment}}

                         {{content}}
                             }
                         }
                         """;
        var input = $$"""
                      class C
                      {
                          void M(int a)
                          { {{comment}}


                      {{content}}
                          }
                      }
                      """;

        // Act & Assert
        AssertRuleResult(expected);
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that one blank line stays between the comments behind an opening brace and a region or end-region directive
    /// </summary>
    /// <param name="blankLines">Further blank lines above the directives in the input</param>
    [TestMethod]
    [DataRow("", DisplayName = "One blank line")]
    [DataRow("\n", DisplayName = "Two blank lines")]
    [Requirement("FMT-BLANK-007")]
    [Requirement("SHARED-BLANK-011")]
    public void BlankLineBetweenCommentsBehindBraceAndRegionDirectiveStays(string blankLines)
    {
        // Arrange
        var input = $$"""
                      class C
                      { /** a */ /* b */ /// c

                      {{blankLines}}    #region R

                          #endregion // R
                      }

                      #region S

                      class D
                      { /** a */ /* b */ /// c

                      {{blankLines}}    #endregion // S
                      }
                      """;
        const string expected = """
                                class C
                                { /** a */ /* b */ /// c

                                    #region R

                                    #endregion // R
                                }

                                #region S

                                class D
                                { /** a */ /* b */ /// c

                                    #endregion // S
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that one blank line stays below comments on a line of their own when a directive or a comment follows it, whether
    /// the input holds one or two
    /// </summary>
    /// <param name="comment">The comments</param>
    /// <param name="content">Lines below the blank line</param>
    [TestMethod]
    [DataRow("/* b */ /// c", "#pragma warning disable CS0168")]
    [DataRow("/* b */ /// c", "        // d")]
    [DataRow("/* b */ /// c", "        /// d")]
    [DataRow("/* b */ /// c", "        /* d */")]
    [DataRow("/** a */ /* b */ /// c", "#pragma warning disable CS0168")]
    [DataRow("/* a\n           b */ /// c", "#pragma warning disable CS0168")]
    [DataRow("/* b */ /** c */ /// d", "#pragma warning disable CS0168")]
    [DataRow("/* b */ /// c\n        /// d", "#pragma warning disable CS0168")]
    [Requirement("FMT-BLANK-010")]
    [Requirement("SHARED-BLANK-011")]
    public void BlankLineBelowCommentsOnTheirOwnLineStaysInFrontOfTrivia(string comment, string content)
    {
        // Arrange
        var expected = $$"""
                         class C
                         {
                             void M(int a)
                             {
                                 a++;

                                 {{comment}}

                         {{content}}
                             }
                         }
                         """;
        var input = $$"""
                      class C
                      {
                          void M(int a)
                          {
                              a++;

                              {{comment}}


                      {{content}}
                          }
                      }
                      """;

        // Act & Assert
        AssertRuleResult(expected);
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the blank line stays in front of a directive behind the last member of the file
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-010")]
    [Requirement("SHARED-BLANK-011")]
    public void BlankLineInFrontOfDirectiveAtTheEndOfTheFileStays()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int _x;
                             }

                             /* b */ /// c

                             #if NEVER
                             #endif
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that the blank lines go where the closing brace itself follows them
    /// </summary>
    /// <param name="blankLines">Further blank lines above the closing braces in the input</param>
    [TestMethod]
    [DataRow("", DisplayName = "One blank line")]
    [DataRow("\n", DisplayName = "Two blank lines")]
    [Requirement("FMT-BLANK-007")]
    [Requirement("SHARED-BLANK-011")]
    public void BlankLinesDirectlyInFrontOfClosingBraceAreRemoved(string blankLines)
    {
        // Arrange
        var input = $$"""
                      class C
                      {
                          void M(int a)
                          { /** a */ /* b */ /// c

                      {{blankLines}}    }

                          void N(int a)
                          {
                              a++;

                              /* b */ /// c

                      {{blankLines}}    }
                      }
                      """;
        const string expected = """
                                class C
                                {
                                    void M(int a)
                                    { /** a */ /* b */ /// c
                                    }

                                    void N(int a)
                                    {
                                        a++;

                                        /* b */ /// c
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the blank line goes where a comment glued to the closing brace follows it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-018")]
    [Requirement("SHARED-BLANK-011")]
    public void BlankLineAboveCommentGluedToClosingBraceIsRemoved()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int a)
                                 { /** a */ /* b */ /// c

                                 /* d */ }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int a)
                                    { /** a */ /* b */ /// c
                                    /* d */ }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the blank line in front of a directive goes when the ordinary comment is the brace's own trailing trivia, when
    /// a line break stands between the two comments, when no ordinary comment stands in front of the <c>///</c> comment, and when a
    /// delimited comment ends the line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-007")]
    [Requirement("FMT-BLANK-010")]
    [Requirement("SHARED-BLANK-011")]
    public void BlankLineThatDirectiveDoesNotNeedIsRemoved()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int a)
                                 { /* b */ /// c

                             #if NEVER
                                     a--;
                             #endif
                                 }

                                 void N(int a)
                                 {
                                     a++;

                                     /* b */
                                     /// c

                             #if NEVER
                                     a--;
                             #endif
                                 }

                                 void O(int a)
                                 { /** a */ /// c

                             #if NEVER
                                     a--;
                             #endif
                                 }

                                 void P(int a)
                                 { /** a */ /* b */

                             #if NEVER
                                     a--;
                             #endif
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int a)
                                    { /* b */ /// c
                                #if NEVER
                                        a--;
                                #endif
                                    }

                                    void N(int a)
                                    {
                                        a++;

                                        /* b */
                                        /// c
                                #if NEVER
                                        a--;
                                #endif
                                    }

                                    void O(int a)
                                    { /** a */ /// c
                                #if NEVER
                                        a--;
                                #endif
                                    }

                                    void P(int a)
                                    { /** a */ /* b */
                                #if NEVER
                                        a--;
                                #endif
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    #endregion // Tests
}