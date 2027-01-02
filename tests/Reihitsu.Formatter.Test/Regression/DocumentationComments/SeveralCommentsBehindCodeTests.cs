using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.DocumentationComments;

/// <summary>
/// Full-pipeline tests for a <c>/** */</c>, a <c>/* */</c>, and a <c>///</c> comment behind the same code, with a comment, a
/// directive, or disabled text below them: comments that document nothing stay behind the code
/// </summary>
[TestClass]
public class SeveralCommentsBehindCodeTests : FormatterTestsBase
{
    #region Tests

    /// <summary>
    /// Verifies the example of FMT-DOC-014: every comment stays behind the statement, and the blank line goes above the comment on a
    /// line of its own below them, also where the next statement needs a blank line above it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-014")]
    [Requirement("FMT-BLANK-011")]
    public void CommentsStayBehindTheCodeInFrontOfACommentOnALineOfItsOwn()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int M(int a)
                                 {
                                     a++; /** a */ /* b */ /// c
                                     // d
                                     return a;
                                 }

                                 void N(int a)
                                 {
                                     a++; /** a */ /* b */ /// c
                                     /* d */
                                     a--;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int M(int a)
                                    {
                                        a++; /** a */ /* b */ /// c

                                        // d
                                        return a;
                                    }

                                    void N(int a)
                                    {
                                        a++; /** a */ /* b */ /// c

                                        /* d */
                                        a--;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the comments stay behind the body of an <c>if</c>, inside the braces the formatter inserts, and that the comment
    /// below them stays in front of the next statement
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-014")]
    [Requirement("FMT-BLANK-011")]
    [Requirement("FMT-STRUCT-026")]
    public void CommentsBehindTheBodyOfAnIfStayInsideTheInsertedBraces()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int a)
                                 {
                                     if (a > 0) a++; /** a */ /* b */ /// c
                                     // d
                                     a--;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        if (a > 0)
                                        {
                                            a++; /** a */ /* b */ /// c
                                        }

                                        // d
                                        a--;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the comments stay behind the comma of an argument, and that the comment below them stands in the column of the
    /// argument it leads
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-014")]
    [Requirement("FMT-BLANK-011")]
    public void CommentsBehindAnArgumentsCommaStayBehindTheComma()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int a, int b)
                                 {
                                     M(1, /** a */ /* b */ /// c
                                       // d
                                       2);
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int a, int b)
                                    {
                                        M(1, /** a */ /* b */ /// c

                                          // d
                                          2);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the comments stay behind the last statement of a switch section, and that the comment below them stands in the
    /// column of the next label
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-014")]
    [Requirement("FMT-BLANK-011")]
    public void CommentsBehindTheLastStatementOfASwitchSectionStayThere()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int M(int a)
                                 {
                                     switch (a)
                                     {
                                         case 1: return 1; /** a */ /* b */ /// c
                                         // d
                                         case 2: return 2;
                                     }

                                     return 0;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int M(int a)
                                    {
                                        switch (a)
                                        {
                                            case 1:
                                                return 1; /** a */ /* b */ /// c

                                            // d
                                            case 2:
                                                return 2;
                                        }

                                        return 0;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the comments stay behind the statement above a directive, which stays a directive, with the blank line that
    /// separates them in the input or a comment line between the two, and next to disabled text
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-014")]
    public void CommentsStayBehindTheCodeInFrontOfADirective()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int M(int a)
                                 {
                                     a++; /** a */ /* b */ /// c

                             #pragma warning disable CS0162
                                     a--;
                                     a++; /** a */ /* b */ /// c
                                     // d
                             #pragma warning restore CS0162
                                     a--;
                                     a++; /** a */ /* b */ /// c

                             #if NEVER
                                     a--;
                             #endif
                                     return a;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int M(int a)
                                    {
                                        a++; /** a */ /* b */ /// c

                                #pragma warning disable CS0162
                                        a--;
                                        a++; /** a */ /* b */ /// c

                                        // d
                                #pragma warning restore CS0162
                                        a--;
                                        a++; /** a */ /* b */ /// c

                                #if NEVER
                                        a--;
                                #endif
                                        return a;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that comments that document nothing stay behind the last member of a region, with one blank line above the
    /// <c>#endregion</c> directive, and behind the last member of a type
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-014")]
    [Requirement("SHARED-BLANK-005")]
    [Requirement("FMT-BLANK-011")]
    public void CommentsStayBehindAMemberInFrontOfAnEndRegionDirective()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 #region R

                                 int _a; /** a */ /* b */ /// c

                                 #endregion // R
                             }

                             class D
                             {
                                 int _a; /** a */ /* b */ /// c
                                 // d
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    #region R

                                    int _a; /** a */ /* b */ /// c

                                    #endregion // R
                                }

                                class D
                                {
                                    int _a; /** a */ /* b */ /// c

                                    // d
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the difference to ordinary comments: the blank line below the comments behind the opening brace of a block stays in
    /// front of a comment or a directive, where it keeps a directive valid
    /// </summary>
    [TestMethod]
    [Requirement("SHARED-BLANK-011")]
    [Requirement("FMT-DOC-014")]
    public void BlankLineBehindABraceStaysInFrontOfACommentOrADirective()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int a)
                                 { /** a */ /* b */ /// c

                                     // d
                                     a++;
                                 }

                                 void N(int a)
                                 { /** a */ /* b */ /// c

                             #pragma warning disable CS0162
                                     a++;
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    #endregion // Tests
}