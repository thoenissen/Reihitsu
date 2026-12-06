using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.LineBreaks;

/// <summary>
/// Full-pipeline tests for the opening parenthesis of a wrapped parenthesized pattern in a case label: where the label
/// introduces the pattern, the parenthesis stays on the line it is written on and joins a combinator or a not in front of
/// it; where the label does not introduce it, the parenthesis starts its own line
/// </summary>
[TestClass]
public class CaseLabelParenthesizedPatternLayoutTests : FormatterTestsBase
{
    #region Methods

    /// <summary>
    /// Verifies the specification example: the opening parenthesis of a parenthesized pattern a case label introduces, directly
    /// or behind a combinator or a not, stays on the line it is written on and joins the combinator or the not, while the
    /// parenthesized pattern written below case, behind the is of a when clause, and in a subpattern starts its own line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-022")]
    public void SpecExampleOpeningParenthesisOfAPatternTheCaseLabelIntroducesStaysOnItsLine()
    {
        // Arrange
        const string input = """
                             class P
                             {
                                 public int A { get; set; }
                             }

                             class C
                             {
                                 void M(object o, int i)
                                 {
                                     switch (i)
                                     {
                                         case (1 or
                                               2):
                                             break;

                                         case 5 or (6 or
                                                    7):
                                             break;

                                         case
                                             (8 or
                                              9):
                                             break;

                                         case > 9 when i is (10 or
                                                             11):
                                             break;

                                         case not
                                             (3 or
                                              4):
                                             break;
                                     }

                                     switch (o)
                                     {
                                         case P { A: (12 or
                                                      13) }:
                                             break;
                                     }
                                 }
                             }
                             """;
        const string expected = """
                                class P
                                {
                                    public int A { get; set; }
                                }

                                class C
                                {
                                    void M(object o, int i)
                                    {
                                        switch (i)
                                        {
                                            case (
                                                     1
                                                     or 2
                                                 ):
                                                break;

                                            case 5
                                                 or (
                                                        6
                                                        or 7
                                                 ):
                                                break;

                                            case
                                                (
                                                    8
                                                    or 9
                                                ):
                                                break;

                                            case > 9 when i is
                                                            (
                                                                10
                                                                or 11
                                                            ):
                                                break;

                                            case not (
                                                         3
                                                         or 4
                                                 ):
                                                break;
                                        }

                                        switch (o)
                                        {
                                            case P {
                                                     A:
                                                     (
                                                         12
                                                         or 13
                                                     )
                                                 }:
                                                break;
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example: the opening parenthesis of a parenthesized pattern a case label introduces, written
    /// on the line below its combinator, joins the combinator
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-017")]
    public void SpecExampleParenthesisWrittenBelowACombinatorOfACaseLabelJoinsTheCombinator()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int i)
                                 {
                                     switch (i)
                                     {
                                         case 1 or
                                             (2 or
                                              3):
                                             break;
                                     }
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int i)
                                    {
                                        switch (i)
                                        {
                                            case 1
                                                 or (
                                                        2
                                                        or 3
                                                 ):
                                                break;
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the opening parenthesis of a parenthesized pattern written on the line below a not joins the not in a case
    /// label, which introduces the pattern, and keeps its own line below the not of an is expression
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-041")]
    public void ParenthesisBehindNotJoinsTheNotInACaseLabelAndKeepsItsLineBehindIsNot()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(object o, int i)
                                 {
                                     switch (i)
                                     {
                                         case not
                                             (3 or
                                              4):
                                             break;
                                     }

                                     var x = o is not
                                         (1 or
                                          2);
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(object o, int i)
                                    {
                                        switch (i)
                                        {
                                            case not (
                                                         3
                                                         or 4
                                                 ):
                                                break;
                                        }

                                        var x = o is not
                                                  (
                                                      1
                                                      or 2
                                                  );
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a wrapped parenthesized pattern a case label introduces keeps its opening parenthesis on the label line
    /// when a when clause follows it, and the when clause starts its own line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-022")]
    public void ParenthesizedLabelPatternFollowedByAWhenClauseKeepsItsParenthesisOnTheLabelLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int i, bool b)
                                 {
                                     switch (i)
                                     {
                                         case (5 or
                                               6) when b:
                                             break;
                                     }
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int i, bool b)
                                    {
                                        switch (i)
                                        {
                                            case (
                                                     5
                                                     or 6
                                                 )
                                                when b:
                                                break;
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a wrapped parenthesized pattern that is the left operand of a combinator in a case label keeps its opening
    /// parenthesis on the label line, and the combinator starts its own line under it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-022")]
    public void ParenthesizedLeftOperandOfACombinatorInACaseLabelKeepsItsParenthesisOnTheLabelLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int i)
                                 {
                                     switch (i)
                                     {
                                         case (7 or
                                               8) or 9:
                                             break;
                                     }
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int i)
                                    {
                                        switch (i)
                                        {
                                            case (
                                                     7
                                                     or 8
                                                 )
                                                 or 9:
                                                break;
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that in a chain of a case label, the opening parentheses of wrapped parenthesized patterns behind and and
    /// behind and not join the and and the not, their content four columns right of the parenthesis and their closing
    /// parenthesis under the label pattern's first token
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-022")]
    public void ParenthesesBehindAndAndNotInAChainOfACaseLabelJoinTheirCombinatorAndTheNot()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int i)
                                 {
                                     switch (i)
                                     {
                                         case > 20 and (< 30 or
                                                        > 40) and not (25 or
                                                                       26):
                                             break;
                                     }
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int i)
                                    {
                                        switch (i)
                                        {
                                            case > 20
                                                 and (
                                                         < 30
                                                         or > 40
                                                 )
                                                 and not (
                                                             25
                                                             or 26
                                                 ):
                                                break;
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the parenthesized pattern behind and in a case label keeps its opening parenthesis on the and line, while
    /// the typed property pattern inside it, which the label does not introduce, puts its opening brace on a line of its own
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-022")]
    public void PropertyPatternInsideAParenthesizedPatternOfACaseLabelIsNotIntroducedByTheLabel()
    {
        // Arrange
        const string input = """
                             class P
                             {
                                 public int A { get; set; }

                                 public int B { get; set; }
                             }

                             class C
                             {
                                 void M(object o)
                                 {
                                     switch (o)
                                     {
                                         case P { A: > 0 } and (P { A: 2,
                                                                    B: 3 } or P { A: 3 }):
                                             break;
                                     }
                                 }
                             }
                             """;
        const string expected = """
                                class P
                                {
                                    public int A { get; set; }

                                    public int B { get; set; }
                                }

                                class C
                                {
                                    void M(object o)
                                    {
                                        switch (o)
                                        {
                                            case P { A: > 0 }
                                                 and (
                                                         P
                                                         {
                                                             A: 2,
                                                             B: 3
                                                         }
                                                         or P { A: 3 }
                                                 ):
                                                break;
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the opening parenthesis of the parenthesized pattern a case label introduces stays on the label line,
    /// while the wrapped parenthesized pattern inside it, which the label does not introduce, starts its own line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-022")]
    public void ParenthesizedPatternInsideTheParenthesizedPatternOfACaseLabelStartsItsOwnLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int i)
                                 {
                                     switch (i)
                                     {
                                         case ((3 or
                                                4)):
                                             break;
                                     }
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int i)
                                    {
                                        switch (i)
                                        {
                                            case (
                                                     (
                                                         3
                                                         or 4
                                                     )
                                                 ):
                                                break;
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a wrapped parenthesized pattern in an element of a list pattern of a case label, which the label does not
    /// introduce, puts its opening parenthesis on a line of its own
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-022")]
    public void ParenthesizedPatternInAListPatternElementOfACaseLabelStartsItsOwnLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(object o)
                                 {
                                     switch (o)
                                     {
                                         case int[] and [(1 or
                                                          2), 3]:
                                             break;
                                     }
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(object o)
                                    {
                                        switch (o)
                                        {
                                            case int[]
                                                 and [
                                                         (
                                                             1
                                                             or 2
                                                         ),
                                                         3
                                                     ]:
                                                break;
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a wrapped parenthesized pattern that starts a switch-expression arm, which no case label introduces, keeps
    /// its opening parenthesis on a line of its own
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-022")]
    public void ParenthesizedPatternOfASwitchExpressionArmStartsItsOwnLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int M(int i)
                                 {
                                     return i switch
                                     {
                                         (1 or
                                          2) => 1,
                                         _ => 0
                                     };
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int M(int i)
                                    {
                                        return i switch
                                               {
                                                   (
                                                       1
                                                       or 2
                                                   ) => 1,
                                                   _ => 0
                                               };
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a parenthesized pattern a case label introduces, written on one line, stays on one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-022")]
    public void ParenthesizedLabelPatternOnOneLineStaysOnOneLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int i)
                                 {
                                     switch (i)
                                     {
                                         case (1 or 2):
                                             break;

                                         case 3 or (4 or 5):
                                             break;

                                         case not (6 or 7):
                                             break;
                                     }
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that the opening parenthesis of a wrapped parenthesized pattern a case label introduces stays on the label line
    /// behind a delimited comment between case and the parenthesis, with its content four columns right of it and its closing
    /// parenthesis under it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-022")]
    public void DelimitedCommentBetweenCaseAndTheParenthesisKeepsTheParenthesisOnTheLabelLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int i)
                                 {
                                     switch (i)
                                     {
                                         case /* c */ (10 or
                                                       11):
                                             break;
                                     }
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int i)
                                    {
                                        switch (i)
                                        {
                                            case /* c */ (
                                                             10
                                                             or 11
                                                         ):
                                                break;
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an end-of-line comment behind the opening parenthesis of a wrapped parenthesized pattern a case label
    /// introduces stays behind the parenthesis on the label line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-022")]
    public void CommentBehindTheOpeningParenthesisOfALabelPatternStaysBehindIt()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int i)
                                 {
                                     switch (i)
                                     {
                                         case ( // e
                                               14 or
                                               15):
                                             break;
                                     }
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int i)
                                    {
                                        switch (i)
                                        {
                                            case ( // e
                                                     14
                                                     or 15
                                                 ):
                                                break;
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the opening parenthesis of a wrapped parenthesized pattern written on the line below case, behind an end-
    /// of-line comment, keeps its line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-022")]
    public void ParenthesisWrittenBelowCaseBehindAnEndOfLineCommentKeepsItsLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int i)
                                 {
                                     switch (i)
                                     {
                                         case // d
                                             (12 or
                                              13):
                                             break;
                                     }
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int i)
                                    {
                                        switch (i)
                                        {
                                            case // d
                                                (
                                                    12
                                                    or 13
                                                ):
                                                break;
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the opening parenthesis of a wrapped parenthesized pattern written below case, behind a directive, keeps
    /// its line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-022")]
    public void ParenthesisWrittenBelowCaseBehindADirectiveKeepsItsLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int i)
                                 {
                                     switch (i)
                                     {
                                         case
                             #if X
                             #endif
                                             (16 or
                                              17):
                                             break;
                                     }
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int i)
                                    {
                                        switch (i)
                                        {
                                            case
                                #if X
                                #endif
                                                (
                                                    16
                                                    or 17
                                                ):
                                                break;
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a comment between the not of a case label and the opening parenthesis of a wrapped parenthesized pattern
    /// on the next line is still refused as unsupported
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    public void CommentBetweenNotAndAParenthesisOnTheNextLineInACaseLabelIsUnsupported()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int i)
                                 {
                                     switch (i)
                                     {
                                         case not /* c */
                                             (3 or
                                              4):
                                             break;
                                     }
                                 }
                             }
                             """;

        // Act & Assert
        AssertUnsupportedFor(PatternCombinatorCommentReason, input, "/* c */");
    }

    /// <summary>
    /// Verifies that an end-of-line comment between the or of a case label and the opening parenthesis of a wrapped
    /// parenthesized pattern on the next line is still refused as unsupported
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    public void CommentBetweenOrAndAParenthesisOnTheNextLineInACaseLabelIsUnsupported()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int i)
                                 {
                                     switch (i)
                                     {
                                         case 5 or // c
                                             (6 or
                                              7):
                                             break;
                                     }
                                 }
                             }
                             """;

        // Act & Assert
        AssertUnsupportedFor(PatternCombinatorCommentReason, input, "// c");
    }

    #endregion // Methods
}