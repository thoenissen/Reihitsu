using Microsoft.CodeAnalysis.CSharp;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.LineBreaks;

/// <summary>
/// Full-pipeline tests for a conditional whose branch is a conditional in parentheses: the branch is a nested conditional,
/// so the conditional and the parenthesized one get one branch per line, with the operators of the parenthesized
/// conditional one level deeper than its own condition; a conditional in another part of a branch is not nested
/// </summary>
[TestClass]
public class ParenthesizedNestedConditionalLayoutTests : FormatterTestsBase
{
    #region Methods

    /// <summary>
    /// Verifies the specification example: a branch that is a conditional in parentheses, also in double parentheses and also
    /// inside a conditional that already spans several lines, is a nested conditional and spreads the conditional and itself,
    /// while a conditional in an operand or an argument of a branch, in the condition, or in a lambda body leaves the
    /// conditional on one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-018")]
    public void SpecExampleABranchThatIsAConditionalInParenthesesIsANestedConditional()
    {
        // Arrange
        const string input = """
                             using System;

                             class C
                             {
                                 int N(int i)
                                 {
                                     return i;
                                 }

                                 void M(bool a, bool b, bool c)
                                 {
                                     var x = a ? (b ? 1 : 2) : 3;
                                     var y = a ? 1 : ((b ? 2 : 3));
                                     var v = a
                                         ? (b ? 1 : 2)
                                         : 3;
                                     var s = a ? (b ? 1 : 2) + 1 : 3;
                                     var t = a ? N(b ? 1 : 2) : 3;
                                     var u = (a ? b : c) ? 1 : 2;
                                     Func<int> f = a ? () => b ? 1 : 2 : null;
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                class C
                                {
                                    int N(int i)
                                    {
                                        return i;
                                    }

                                    void M(bool a, bool b, bool c)
                                    {
                                        var x = a
                                                    ? (b
                                                           ? 1
                                                           : 2)
                                                    : 3;
                                        var y = a
                                                    ? 1
                                                    : ((b
                                                            ? 2
                                                            : 3));
                                        var v = a
                                                    ? (b
                                                           ? 1
                                                           : 2)
                                                    : 3;
                                        var s = a ? (b ? 1 : 2) + 1 : 3;
                                        var t = a ? N(b ? 1 : 2) : 3;
                                        var u = (a ? b : c) ? 1 : 2;
                                        Func<int> f = a ? () => b ? 1 : 2 : null;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example: the operators of a conditional in parentheses stand one level deeper than the first
    /// token of its own condition, not one level deeper than the operators of the conditional that holds it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-INDENT-020")]
    public void SpecExampleAConditionalInParenthesesStartsAStairOfItsOwn()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int M(bool a, bool b)
                                 {
                                     return a
                                     ? (b
                                     ? 1
                                     : 2)
                                     : 3;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int M(bool a, bool b)
                                    {
                                        return a
                                                   ? (b
                                                          ? 1
                                                          : 2)
                                                   : 3;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a conditional in parentheses that is the false branch is a nested conditional: the conditional and the
    /// parenthesized one get one branch per line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-018")]
    public void ParenthesizedConditionalInTheFalseBranchIsANestedConditional()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int M(bool a, bool b)
                                 {
                                     var z = a ? 1 : (b ? 2 : 3);

                                     return z;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int M(bool a, bool b)
                                    {
                                        var z = a
                                                    ? 1
                                                    : (b
                                                           ? 2
                                                           : 3);

                                        return z;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a conditional in parentheses that is a branch of a nested conditional of a bare stair is spread too, with
    /// its operators one level deeper than its own condition
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-018")]
    public void ParenthesizedConditionalInABranchOfABareStairIsSpread()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(bool a, bool b, bool c)
                                 {
                                     var r = a ? b ? (c ? 1 : 2) : 3 : 4;
                                     var k = a ? 1 : b ? 2 : (c ? 3 : 4);
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(bool a, bool b, bool c)
                                    {
                                        var r = a
                                                    ? b
                                                        ? (c
                                                               ? 1
                                                               : 2)
                                                        : 3
                                                    : 4;
                                        var k = a
                                                    ? 1
                                                    : b
                                                        ? 2
                                                        : (c
                                                               ? 3
                                                               : 4);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a conditional in parentheses in the condition, which holds a parenthesized nested conditional of its own,
    /// is spread, and that the conditional whose condition then spans several lines is spread too
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-018")]
    public void ConditionalWhoseConditionHoldsAParenthesizedNestedConditionalIsSpread()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(bool a, bool b, bool x, bool y, bool z)
                                 {
                                     var u = (a ? (b ? x : y) : z) ? 1 : 2;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(bool a, bool b, bool x, bool y, bool z)
                                    {
                                        var u = (a
                                                     ? (b
                                                            ? x
                                                            : y)
                                                     : z)
                                                    ? 1
                                                    : 2;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a conditional in parentheses inside a branch that is itself a conditional in parentheses is spread at
    /// every level, each stair starting from its own condition
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-018")]
    public void ParenthesizedConditionalInsideAParenthesizedBranchIsSpreadAtEveryLevel()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(bool a, bool b, bool c)
                                 {
                                     var p = a ? (b ? (c ? 1 : 2) : 3) : 4;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(bool a, bool b, bool c)
                                    {
                                        var p = a
                                                    ? (b
                                                           ? (c
                                                                  ? 1
                                                                  : 2)
                                                           : 3)
                                                    : 4;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a branch in parentheses whose conditional holds a bare nested conditional is spread, the bare nested
    /// conditional one level deeper than the parenthesized conditional's operators
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-018")]
    public void ParenthesizedBranchHoldingABareStairIsSpread()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(bool a, bool b, bool c)
                                 {
                                     var q = a ? (b ? 1 : c ? 2 : 3) : 4;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(bool a, bool b, bool c)
                                    {
                                        var q = a
                                                    ? (b
                                                           ? 1
                                                           : c
                                                               ? 2
                                                               : 3)
                                                    : 4;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a branch that casts, negates, or accesses a member of a conditional in parentheses is not itself a
    /// conditional, so the conditional stays on one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-018")]
    public void CastNegationOrMemberAccessOfAParenthesizedConditionalIsNotANestedConditional()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(bool a, bool b, bool c)
                                 {
                                     var x = a ? (int)(b ? 1 : 2) : 3;
                                     var y = a ? !(b ? a : c) : c;
                                     var z = a ? (b ? 1 : 2).ToString() : "x";
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that a conditional whose branch is a conditional in parentheses is spread in the argument of a constructor
    /// initializer, in an expression body, in a property initializer, and in the only argument of an attribute
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-018")]
    public void ParenthesizedNestedConditionalIsSpreadInAConstructorInitializerAnExpressionBodyAPropertyInitializerAndAnAttributeArgument()
    {
        // Arrange
        const string input = """
                             using System;

                             [AttributeUsage(AttributeTargets.All)]
                             class AAttribute : Attribute
                             {
                                 public AAttribute(int x)
                                 {
                                 }
                             }

                             class B
                             {
                                 public B(int x)
                                 {
                                 }
                             }

                             class C : B
                             {
                                 const bool T = true;
                                 const bool F = false;

                                 C(bool a, bool b)
                                     : base(a ? (b ? 1 : 2) : 3)
                                 {
                                 }

                                 int Q => T ? (F ? 1 : 2) : 3;

                                 int R { get; } = T ? (F ? 1 : 2) : 3;

                                 [A(T ? (F ? 1 : 2) : 3)]
                                 void M()
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                [AttributeUsage(AttributeTargets.All)]
                                class AAttribute : Attribute
                                {
                                    public AAttribute(int x)
                                    {
                                    }
                                }

                                class B
                                {
                                    public B(int x)
                                    {
                                    }
                                }

                                class C : B
                                {
                                    const bool T = true;
                                    const bool F = false;

                                    C(bool a, bool b)
                                        : base(a
                                                   ? (b
                                                          ? 1
                                                          : 2)
                                                   : 3)
                                    {
                                    }

                                    int Q => T
                                                 ? (F
                                                        ? 1
                                                        : 2)
                                                 : 3;

                                    int R { get; } = T
                                                         ? (F
                                                                ? 1
                                                                : 2)
                                                         : 3;

                                    [A(T
                                           ? (F
                                                  ? 1
                                                  : 2)
                                           : 3)]
                                    void M()
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a conditional whose branch is a conditional in parentheses is spread in the only argument of a call, as
    /// the body of a lambda, as the value of an assignment, as the condition of an if statement, and behind yield return
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-018")]
    public void ParenthesizedNestedConditionalIsSpreadInAnArgumentALambdaBodyAnAssignmentAnIfConditionAndAYieldReturn()
    {
        // Arrange
        const string input = """
                             using System;
                             using System.Collections.Generic;

                             class C
                             {
                                 int N(int i)
                                 {
                                     return i;
                                 }

                                 IEnumerable<int> M(bool a, bool b, int n)
                                 {
                                     var x = N(a ? (b ? 1 : 2) : 3);

                                     Func<int> f = () => a ? (b ? 1 : 2) : 3;

                                     n = a ? (b ? 1 : 2) : 3;

                                     if (a ? (b ? a : b) : a)
                                     {
                                     }

                                     yield return a ? (b ? 1 : 2) : 3;
                                 }
                             }
                             """;
        const string expected = """
                                using System;
                                using System.Collections.Generic;

                                class C
                                {
                                    int N(int i)
                                    {
                                        return i;
                                    }

                                    IEnumerable<int> M(bool a, bool b, int n)
                                    {
                                        var x = N(a
                                                      ? (b
                                                             ? 1
                                                             : 2)
                                                      : 3);

                                        Func<int> f = () => a
                                                                ? (b
                                                                       ? 1
                                                                       : 2)
                                                                : 3;

                                        n = a
                                                ? (b
                                                       ? 1
                                                       : 2)
                                                : 3;

                                        if (a
                                                ? (b
                                                       ? a
                                                       : b)
                                                : a)
                                        {
                                        }

                                        yield return a
                                                         ? (b
                                                                ? 1
                                                                : 2)
                                                         : 3;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a conditional whose branch is a conditional in parentheses is spread as the value of a member of an object
    /// initializer and of an anonymous object, in one pass
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-018")]
    public void ParenthesizedNestedConditionalIsSpreadInAnObjectInitializerAndAnAnonymousObject()
    {
        // Arrange
        const string input = """
                             class D
                             {
                                 public int X { get; set; }
                             }

                             class C
                             {
                                 void M(bool a, bool b)
                                 {
                                     var o = new D { X = a ? (b ? 1 : 2) : 3 };

                                     var n = new { X = a ? (b ? 1 : 2) : 3, Y = 4 };
                                 }
                             }
                             """;
        const string expected = """
                                class D
                                {
                                    public int X { get; set; }
                                }

                                class C
                                {
                                    void M(bool a, bool b)
                                    {
                                        var o = new D
                                                {
                                                    X = a
                                                            ? (b
                                                                   ? 1
                                                                   : 2)
                                                            : 3
                                                };

                                        var n = new
                                                {
                                                    X = a
                                                            ? (b
                                                                   ? 1
                                                                   : 2)
                                                            : 3,
                                                    Y = 4
                                                };
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a conditional whose branch is a conditional in parentheses is spread as an element of a tuple and of an
    /// array initializer: the tuple, now spanning several lines, puts the element behind the conditional on a line of its
    /// own, and the array initializer puts its braces on lines of their own at the column of its <c>new</c> while its element list
    /// keeps the author's layout
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-018")]
    [Requirement("FMT-BREAK-046")]
    [Requirement("FMT-BREAK-100")]
    [Requirement("FMT-INDENT-022")]
    public void ParenthesizedNestedConditionalInATupleAndAnArrayInitializerIsSpread()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(bool a, bool b)
                                 {
                                     var t = (a ? (b ? 1 : 2) : 3, 4);

                                     var r = new[] { a ? (b ? 1 : 2) : 3, 4 };
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(bool a, bool b)
                                    {
                                        var t = (a
                                                     ? (b
                                                            ? 1
                                                            : 2)
                                                     : 3,
                                                 4);

                                        var r = new[]
                                                {
                                                    a
                                                        ? (b
                                                               ? 1
                                                               : 2)
                                                        : 3, 4
                                                };
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a conditional whose branch is a conditional in parentheses is spread in the when clause of a case label
    /// and in the expression of a switch-expression arm
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-018")]
    public void ParenthesizedNestedConditionalIsSpreadInAWhenClauseAndASwitchExpressionArm()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int M(bool a, bool b, int i)
                                 {
                                     switch (i)
                                     {
                                         case 1 when a ? (b ? a : b) : a:
                                             break;
                                     }

                                     var w = i switch
                                     {
                                         1 => a ? (b ? 1 : 2) : 3,
                                         _ => 0
                                     };

                                     return w;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int M(bool a, bool b, int i)
                                    {
                                        switch (i)
                                        {
                                            case 1 when a
                                                            ? (b
                                                                   ? a
                                                                   : b)
                                                            : a:
                                                break;
                                        }

                                        var w = i switch
                                                {
                                                    1 => a
                                                             ? (b
                                                                    ? 1
                                                                    : 2)
                                                             : 3,
                                                    _ => 0
                                                };

                                        return w;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a conditional whose branch is a conditional in parentheses is spread inside the hole of a non-verbatim
    /// interpolated string under the newest language version
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-018")]
    public void ParenthesizedNestedConditionalIsSpreadInsideAnInterpolationHoleFromCSharp11()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 string M(bool a, bool b)
                                 {
                                     return $"{(a ? (b ? 1 : 2) : 3)}";
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    string M(bool a, bool b)
                                    {
                                        return $"{(a
                                                       ? (b
                                                              ? 1
                                                              : 2)
                                                       : 3)}";
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a conditional whose branch is a conditional in parentheses stays on one line inside the hole of a non-
    /// verbatim interpolated string under C# 10, which allows no line break there
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-044")]
    public void ParenthesizedNestedConditionalStaysOnOneLineInsideAnInterpolationHoleBeforeCSharp11()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 string M(bool a, bool b)
                                 {
                                     return $"{(a ? (b ? 1 : 2) : 3)}";
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input, null, CSharpParseOptions.Default.WithLanguageVersion(LanguageVersion.CSharp10));
    }

    /// <summary>
    /// Verifies that delimited comments in front of the ? and the : of a conditional in parentheses stay at the end of the line
    /// of the token in front of them when that conditional is spread
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-018")]
    public void CommentsInFrontOfTheOperatorsOfAParenthesizedNestedConditionalStayBehindTheirTokens()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(bool a, bool b)
                                 {
                                     var x = a ? (b /* c */ ? 1 /* d */ : 2) : 3;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(bool a, bool b)
                                    {
                                        var x = a
                                                    ? (b /* c */
                                                           ? 1 /* d */
                                                           : 2)
                                                    : 3;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a delimited comment and an end-of-line comment in front of the ? of a conditional stay at the end of the
    /// condition's line when its parenthesized nested conditional is spread
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-018")]
    public void CommentsInFrontOfTheOuterOperatorsKeepTheirLineWhenAParenthesizedBranchIsSpread()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(bool a, bool b)
                                 {
                                     var v = a /* c */ ? (b ? 1 : 2) : 3;

                                     var w = a // c
                                         ? (b ? 1 : 2)
                                         : 3;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(bool a, bool b)
                                    {
                                        var v = a /* c */
                                                    ? (b
                                                           ? 1
                                                           : 2)
                                                    : 3;

                                        var w = a // c
                                                    ? (b
                                                           ? 1
                                                           : 2)
                                                    : 3;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a directive in front of the ? of a conditional stays where it is when the conditional's parenthesized
    /// nested conditional is spread
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-018")]
    public void DirectiveInFrontOfTheOuterOperatorStaysWhenAParenthesizedBranchIsSpread()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(bool a, bool b)
                                 {
                                     var y = a
                             #if X
                             #endif
                                         ? (b ? 1 : 2)
                                         : 3;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(bool a, bool b)
                                    {
                                        var y = a
                                #if X
                                #endif
                                                    ? (b
                                                           ? 1
                                                           : 2)
                                                    : 3;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that delimited comments between the opening parenthesis and the condition and between the false branch and the
    /// closing parenthesis of a nested conditional in parentheses stay behind the token that carries them when that conditional
    /// is spread, and that the space between each comment and the token behind it follows the rule of that gap
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-018")]
    [Requirement("FMT-SPACE-013")]
    [Requirement("FMT-SPACE-045")]
    public void CommentsInsideTheParenthesesOfASpreadNestedConditionalStayBehindTheirTokens()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(bool a, bool b)
                                 {
                                     var x = a ? ( /* e */ b ? 1 : 2 /* f */ ) : 3;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(bool a, bool b)
                                    {
                                        var x = a
                                                    ? ( /* e */ b
                                                                    ? 1
                                                                    : 2 /* f */)
                                                    : 3;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    #endregion // Methods
}