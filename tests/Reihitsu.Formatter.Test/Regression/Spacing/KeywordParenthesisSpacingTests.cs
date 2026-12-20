using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.Spacing;

/// <summary>
/// Full-pipeline tests for the space between a keyword and the parenthesis its expression owns: <c>typeof</c>, <c>default</c>,
/// <c>sizeof</c>, <c>checked</c>, <c>unchecked</c>, <c>__makeref</c>, <c>__reftype</c>, and <c>__refvalue</c> lose the space, while
/// a parenthesis that belongs to another node behind the keyword keeps its gap
/// </summary>
[TestClass]
public class KeywordParenthesisSpacingTests : FormatterTestsBase
{
    #region Tests

    /// <summary>
    /// Verifies the specification example: every keyword that owns its parenthesis loses the space or the run of spaces in front
    /// of it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-035")]
    public void SpecExampleEveryKeywordLosesTheSpaceInFrontOfItsParenthesis()
    {
        // Arrange
        const string input = """
                             using System.Collections.Generic;

                             class C
                             {
                                 void M(int a)
                                 {
                                     var t = typeof (C);
                                     var u = typeof  (List<int>);
                                     var d = default (int);
                                     var c = checked (a + 1);
                                     var k = unchecked (a + 1);
                                     var s = sizeof (int);
                                     var r = __makeref (a);
                                     var y = __reftype (r);
                                     var v = __refvalue (r, int);
                                 }
                             }
                             """;
        const string expected = """
                                using System.Collections.Generic;

                                class C
                                {
                                    void M(int a)
                                    {
                                        var t = typeof(C);
                                        var u = typeof(List<int>);
                                        var d = default(int);
                                        var c = checked(a + 1);
                                        var k = unchecked(a + 1);
                                        var s = sizeof(int);
                                        var r = __makeref(a);
                                        var y = __reftype(r);
                                        var v = __refvalue(r, int);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the parents of the keyword's expression besides a local's value: an attribute argument, a parameter's default
    /// value, a constant, a field initializer, an interpolation hole, an argument, and a nested keyword expression each lose the
    /// space, and a tab in the gap goes too
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-035")]
    public void KeywordExpressionsInEveryParentAreTight()
    {
        // Arrange
        const string input = """
                             using System;

                             class AAttribute : Attribute
                             {
                                 public AAttribute(Type t)
                                 {
                                 }
                             }

                             class C
                             {
                                 const int Size = sizeof (long);

                                 Type _t = typeof (int[]);

                                 [A(typeof (C))]
                                 void M(int a = default (int))
                                 {
                                     var s = $"{typeof (C)} {default (int)}";
                                     N(checked (a * unchecked	(a + 1)));
                                     var g = typeof (Action<>);
                                 }

                                 void N(int a)
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                class AAttribute : Attribute
                                {
                                    public AAttribute(Type t)
                                    {
                                    }
                                }

                                class C
                                {
                                    const int Size = sizeof(long);

                                    Type _t = typeof(int[]);

                                    [A(typeof(C))]
                                    void M(int a = default(int))
                                    {
                                        var s = $"{typeof(C)} {default(int)}";

                                        N(checked(a * unchecked(a + 1)));

                                        var g = typeof(Action<>);
                                    }

                                    void N(int a)
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the other side of the rule: the <c>checked</c> and <c>unchecked</c> of a statement have a block, whose brace keeps
    /// its one space, and the <c>default</c> literal has no parenthesis
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-035")]
    public void KeywordsWithoutTheirOwnParenthesisAreNotTightened()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int M(int a)
                                 {
                                     checked {
                                         a++;
                                     }

                                     unchecked {
                                         a--;
                                     }

                                     return a > 0 ? default : a;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int M(int a)
                                    {
                                        checked
                                        {
                                            a++;
                                        }

                                        unchecked
                                        {
                                            a--;
                                        }

                                        return a > 0 ? default : a;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a comment the keyword carries keeps its place and the parenthesis follows it without a space, and that a
    /// delimited documentation comment the parenthesis carries keeps the space in front of it while the space behind it goes
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-035")]
    [Requirement("FMT-SPACE-013")]
    [Requirement("FMT-SPACE-014")]
    public void CommentInTheGapKeepsItsPlace()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                     var t = typeof /* c */ (C);
                                     var d = default /** d */ (int);
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M()
                                    {
                                        var t = typeof /* c */(C);
                                        var d = default /** d */(int);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a directive between a keyword and its parenthesis keeps the line break in the gap: the rule decides only a
    /// gap on one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-001")]
    public void DirectiveInTheGapKeepsItsLineBreak()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                     var t = typeof
                             #if DEBUG
                             #endif
                                         (C);
                                 }
                             }
                             """;

        // Act & Assert
        AssertLineBreakIsKept(input, "#endif", "(C);");
    }

    #endregion // Tests
}