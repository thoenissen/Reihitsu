using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.BlankLines;

/// <summary>
/// Full-pipeline tests for the blank lines below an opening brace with a comment behind it: the comment belongs
/// to the brace's line, so no blank line stands below it, and a comment on a line of its own does not
/// </summary>
[TestClass]
public class CommentBehindOpeningBraceTests : FormatterTestsBase
{
    #region Tests

    /// <summary>
    /// Verifies that no blank line stands between a comment behind an opening brace and the region or end-region
    /// directive below it, whether the input holds none, one, or two, in a class, an enum, and a namespace
    /// </summary>
    /// <param name="comment">Text behind the opening brace</param>
    /// <param name="blankLines">Blank lines above the directive in the input</param>
    [TestMethod]
    [DataRow("// a", "")]
    [DataRow("// a", "\n")]
    [DataRow("// a", "\n\n")]
    [DataRow("/* a */", "")]
    [DataRow("/* a */", "\n")]
    [DataRow("/* a */", "\n\n")]
    [DataRow("/* a\n     b */", "")]
    [DataRow("/* a\n     b */", "\n")]
    [DataRow("/* a\n     b */", "\n\n")]
    [Requirement("FMT-BLANK-007")]
    [Requirement("SHARED-BLANK-005")]
    [Requirement("SHARED-BLANK-010")]
    public void NoBlankLineStandsBetweenCommentBehindBraceAndRegionDirective(string comment, string blankLines)
    {
        // Arrange
        var input = $$"""
                      namespace N
                      { {{comment}}
                      {{blankLines}}    #region N

                          class C
                          { {{comment}}
                      {{blankLines}}        #region R

                              int _x;

                              #endregion // R
                          }

                          enum E
                          { {{comment}}
                      {{blankLines}}        #region R

                              A

                              #endregion // R
                          }

                          class D
                          { {{comment}}
                      {{blankLines}}        #endregion // N

                              int _x;
                          }
                      }
                      """;
        var expected = $$"""
                         namespace N
                         { {{comment}}
                             #region N

                             class C
                             { {{comment}}
                                 #region R

                                 int _x;

                                 #endregion // R
                             }

                             enum E
                             { {{comment}}
                                 #region R

                                 A

                                 #endregion // R
                             }

                             class D
                             { {{comment}}
                                 #endregion // N

                                 int _x;
                             }
                         }
                         """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a delimited documentation comment behind an opening brace that documents the declaration below the region
    /// directive moves onto a line of its own, with one blank line between it and the region or end-region directive, whether
    /// the input holds none, one, or two, in a class, an enum, and a namespace
    /// </summary>
    /// <param name="comment">Text behind the opening brace</param>
    /// <param name="blankLines">Blank lines above the directive in the input</param>
    [TestMethod]
    [DataRow("/** a */", "")]
    [DataRow("/** a */", "\n")]
    [DataRow("/** a */", "\n\n")]
    [DataRow("/** a\n     b */", "")]
    [DataRow("/** a\n     b */", "\n")]
    [DataRow("/** a\n     b */", "\n\n")]
    [DataRow("/** a */ // b", "")]
    [DataRow("/** a */ // b", "\n")]
    [DataRow("/** a */ // b", "\n\n")]
    [Requirement("FMT-BLANK-010")]
    [Requirement("FMT-DOC-001")]
    [Requirement("SHARED-BLANK-005")]
    public void OneBlankLineStandsBetweenDocumentationCommentMovedOffTheBraceAndRegionDirective(string comment, string blankLines)
    {
        // Arrange
        var input = $$"""
                      namespace N
                      { {{comment}}
                      {{blankLines}}    #region N

                          class C
                          { {{comment}}
                      {{blankLines}}        #region R

                              int _x;

                              #endregion // R
                          }

                          enum E
                          { {{comment}}
                      {{blankLines}}        #region R

                              A

                              #endregion // R
                          }

                          class D
                          { {{comment}}
                      {{blankLines}}        #endregion // N

                              int _x;
                          }
                      }
                      """;
        var expected = $$"""
                         namespace N
                         {
                             {{comment}}

                             #region N

                             class C
                             {
                                 {{comment}}

                                 #region R

                                 int _x;

                                 #endregion // R
                             }

                             enum E
                             {
                                 {{comment}}

                                 #region R

                                 A

                                 #endregion // R
                             }

                             class D
                             {
                                 {{comment}}

                                 #endregion // N

                                 int _x;
                             }
                         }
                         """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a delimited documentation comment that documents the member below the brace moves onto a line of its own
    /// and keeps the blank line between it and the region directive
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-001")]
    [Requirement("FMT-BLANK-010")]
    [Requirement("SHARED-BLANK-005")]
    public void DelimitedDocumentationCommentMovedOffTheBraceKeepsTheBlankLineAboveTheRegionDirective()
    {
        // Arrange
        const string input = """
                             class C
                             { /** Doc */

                                 #region A

                                 int _a;

                                 #endregion // A
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    /** Doc */

                                    #region A

                                    int _a;

                                    #endregion // A
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the blank line below several comments behind the brace goes, also when one of them is a documentation
    /// comment that documents nothing
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-014")]
    [Requirement("FMT-BLANK-007")]
    [Requirement("SHARED-BLANK-010")]
    public void BlankLineBelowSeveralCommentsBehindBraceIsRemoved()
    {
        // Arrange
        const string input = """
                             class C
                             { /* a */ // b

                                 int _x;

                                 void M(int a)
                                 { /* a */ /** b */

                                     a++;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                { /* a */ // b
                                    int _x;

                                    void M(int a)
                                    { /* a */ /** b */
                                        a++;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that no blank line stands between the comments behind the brace and a comment on a line of its own
    /// below them, whether or not the input holds one
    /// </summary>
    /// <param name="blankLine">Blank line above the own-line comment in the input</param>
    [TestMethod]
    [DataRow("", DisplayName = "No blank line")]
    [DataRow("\n", DisplayName = "One blank line")]
    [Requirement("FMT-BLANK-007")]
    [Requirement("SHARED-BLANK-010")]
    public void NoBlankLineStandsBetweenCommentsBehindBraceAndOwnLineComment(string blankLine)
    {
        // Arrange
        var input = $$"""
                      class C
                      { /* a */ // b
                      {{blankLine}}    // own line
                          int _x;
                      }
                      """;
        const string expected = """
                                class C
                                { /* a */ // b
                                    // own line
                                    int _x;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that exactly one blank line stands between a comment on a line of its own below the brace's line and
    /// a region directive, whether the input holds none, one, or two
    /// </summary>
    /// <param name="comment">Comment on the line below the brace's line</param>
    /// <param name="blankLines">Blank lines above the directive in the input</param>
    [TestMethod]
    [DataRow("// own line", "")]
    [DataRow("// own line", "\n")]
    [DataRow("// own line", "\n\n")]
    [DataRow("/** own */", "")]
    [DataRow("/** own */", "\n")]
    [DataRow("/** own */", "\n\n")]
    [Requirement("SHARED-BLANK-005")]
    [Requirement("SHARED-BLANK-010")]
    public void OneBlankLineStandsBetweenOwnLineCommentBelowBraceLineAndRegionDirective(string comment, string blankLines)
    {
        // Arrange
        var input = $$"""
                      class C
                      { // note
                          {{comment}}
                      {{blankLines}}    #region R

                          int _x;

                          #endregion // R
                      }
                      """;
        var expected = $$"""
                         class C
                         { // note
                             {{comment}}

                             #region R

                             int _x;

                             #endregion // R
                         }
                         """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a blank line below a comment on a line of its own stays, with and without a comment behind the
    /// brace
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-007")]
    [Requirement("SHARED-BLANK-005")]
    [Requirement("SHARED-BLANK-010")]
    public void BlankLineBelowOwnLineCommentStays()
    {
        // Arrange
        const string input = """
                             class C
                             { // note
                                 // own line

                                 #region R

                                 int _x;

                                 #endregion // R

                                 void M(int a)
                                 { // note
                                     // own line

                                     a++;
                                 }

                                 void N(int a)
                                 {
                                     // own line

                                     a++;
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that no blank line stands above a region directive below a brace that moves to a line of its own
    /// together with the comment behind it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-007")]
    [Requirement("SHARED-BLANK-005")]
    public void RegionDirectiveBelowBraceMovedToItsOwnLineHasNoBlankLine()
    {
        // Arrange
        const string input = """
                             class C { // note

                                 #region R

                                 int _x;

                                 #endregion // R
                             }
                             """;
        const string expected = """
                                class C
                                { // note
                                    #region R

                                    int _x;

                                    #endregion // R
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a <c>///</c> comment that moves from behind the brace onto a line of its own has one blank line
    /// between it and the region directive, whether or not the input holds one
    /// </summary>
    /// <param name="blankLine">Blank line above the directive in the input</param>
    [TestMethod]
    [DataRow("", DisplayName = "No blank line")]
    [DataRow("\n", DisplayName = "One blank line")]
    [Requirement("FMT-BLANK-010")]
    public void DocumentationCommentMovedToItsOwnLineIsSeparatedFromRegionDirective(string blankLine)
    {
        // Arrange
        var input = $$"""
                      class C
                      { /// a
                      {{blankLine}}    #region R

                          int _x;

                          #endregion // R
                      }
                      """;
        const string expected = """
                                class C
                                {
                                    /// a

                                    #region R

                                    int _x;

                                    #endregion // R
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a <c>///</c> comment that stays behind the brace, because no declaration follows it, has no
    /// blank line between it and the region directive below the brace's line
    /// </summary>
    /// <param name="blankLine">Blank line above the directive in the input</param>
    [TestMethod]
    [DataRow("", DisplayName = "No blank line")]
    [DataRow("\n", DisplayName = "One blank line")]
    [Requirement("FMT-BLANK-010")]
    [Requirement("SHARED-BLANK-005")]
    [Requirement("SHARED-BLANK-010")]
    public void DocumentationCommentThatStaysBehindBraceIsNotSeparatedFromRegionDirective(string blankLine)
    {
        // Arrange
        var input = $$"""
                      class C
                      { /// a
                      {{blankLine}}    #region R

                          #endregion // R
                      }
                      """;
        const string expected = """
                                class C
                                { /// a
                                    #region R

                                    #endregion // R
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the example of FMT-BLANK-007: the blank line below the brace goes when a documentation comment moves off the brace with
    /// an ordinary comment behind it, while the one below such comments on a line of their own and the one above a region directive stay
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-007")]
    [Requirement("FMT-BLANK-010")]
    [Requirement("FMT-DOC-001")]
    [Requirement("FMT-DOC-002")]
    public void BlankLineBelowCommentsMovedOffTheBraceIsRemoved()
    {
        // Arrange
        const string input = """
                             class C
                             { /** a */ // b

                                 int _a;
                             }

                             enum E
                             { /* x */ /** a */ /* b */

                                 First
                             }

                             class D
                             {
                                 /** a */ // b

                                 int _a;
                             }

                             class F
                             { /** a */ // b

                                 #region R

                                 int _a;

                                 #endregion // R
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    /** a */ // b
                                    int _a;
                                }

                                enum E
                                { /* x */
                                    /** a */ /* b */
                                    First
                                }

                                class D
                                {
                                    /** a */ // b

                                    int _a;
                                }

                                class F
                                {
                                    /** a */ // b

                                    #region R

                                    int _a;

                                    #endregion // R
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that no blank line stands below a documentation comment that moves off the brace, whether the input holds none, one, or
    /// two, in a namespace, a type, and an enum, also in front of a comment line and of a directive that is no region directive
    /// </summary>
    /// <param name="comment">Text behind the opening brace</param>
    /// <param name="blankLines">Blank lines below the brace's line in the input</param>
    [TestMethod]
    [DataRow("/** a */ // b", "")]
    [DataRow("/** a */ // b", "\n")]
    [DataRow("/** a */ // b", "\n\n")]
    [DataRow("/** a */ /* b */", "")]
    [DataRow("/** a */ /* b */", "\n")]
    [DataRow("/** a */ /* b */", "\n\n")]
    [DataRow("/** a */", "")]
    [DataRow("/** a */", "\n")]
    [DataRow("/** a */", "\n\n")]
    [Requirement("FMT-BLANK-007")]
    [Requirement("FMT-DOC-001")]
    public void NoBlankLineStandsBelowCommentsMovedOffTheBrace(string comment, string blankLines)
    {
        // Arrange
        var input = $$"""
                      namespace N
                      { {{comment}}
                      {{blankLines}}    struct S
                          { {{comment}}
                      {{blankLines}}        int _a;
                          }

                          enum E
                          { {{comment}}
                      {{blankLines}}        A
                          }

                          class C
                          { {{comment}}
                      {{blankLines}}        // own line
                              int _a;
                          }

                          class D
                          { {{comment}}
                      {{blankLines}}#pragma warning disable CS0169
                              int _a;
                          }
                      }
                      """;
        var expected = $$"""
                         namespace N
                         {
                             {{comment}}
                             struct S
                             {
                                 {{comment}}
                                 int _a;
                             }

                             enum E
                             {
                                 {{comment}}
                                 A
                             }

                             class C
                             {
                                 {{comment}}
                                 // own line
                                 int _a;
                             }

                             class D
                             {
                                 {{comment}}
                         #pragma warning disable CS0169
                                 int _a;
                             }
                         }
                         """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    #endregion // Tests
}