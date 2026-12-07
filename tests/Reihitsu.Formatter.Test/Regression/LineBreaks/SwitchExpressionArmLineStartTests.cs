using Microsoft.CodeAnalysis.CSharp;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.LineBreaks;

/// <summary>
/// Full-pipeline tests for the arms of a switch expression: every arm starts its own line, a comma and a trailing comma stay
/// behind their arm, an arm behind a multi-line arm value starts the line behind it, and a comma that starts a line between two
/// arms moves behind the arm in front of it (FMT-BREAK-060, FMT-BREAK-038)
/// </summary>
[TestClass]
public class SwitchExpressionArmLineStartTests : FormatterTestsBase
{
    #region Tests

    /// <summary>
    /// Verifies the requirement's first example: arms that share a line, a trailing comma, a <c>when</c> clause, and arms behind
    /// a nested switch expression and an anonymous method each start their own line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-060")]
    public void RequirementExampleEveryArmStartsItsOwnLine()
    {
        const string input = """
                             using System;

                             class C
                             {
                                 int M(int a, int v)
                                 {
                                     var s = a switch { 1 => 2, _ => 3 };
                                     var t = a switch { 1 when v > 0 => 2, _ => 3, };
                                     var u = a switch { 1 => a switch { 2 => 3, _ => 4 }, _ => 5 };

                                     return s + t + u;
                                 }

                                 object N(int v)
                                 {
                                     return P(v switch { 1 => delegate { return 1; }, _ => null });
                                 }

                                 object P(Func<int> f)
                                 {
                                     return f;
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                class C
                                {
                                    int M(int a, int v)
                                    {
                                        var s = a switch
                                                {
                                                    1 => 2,
                                                    _ => 3
                                                };
                                        var t = a switch
                                                {
                                                    1 when v > 0 => 2,
                                                    _ => 3,
                                                };
                                        var u = a switch
                                                {
                                                    1 => a switch
                                                         {
                                                             2 => 3,
                                                             _ => 4
                                                         },
                                                    _ => 5
                                                };

                                        return s + t + u;
                                    }

                                    object N(int v)
                                    {
                                        return P(v switch
                                                 {
                                                     1 => delegate
                                                          {
                                                              return 1;
                                                          },
                                                     _ => null
                                                 });
                                    }

                                    object P(Func<int> f)
                                    {
                                        return f;
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the requirement's second example: a comment behind a comma stays behind it, a comment in front of a comma on the
    /// arm's line stays in front of it, and a <c>//</c> comment behind the trailing comma keeps ending its line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-060")]
    public void RequirementExampleCommentsBetweenArmsStayOnTheirArmsLine()
    {
        const string input = """
                             class C
                             {
                                 int M(int x)
                                 {
                                     var s = x switch
                                     {
                                         1 => 2, /* c */ 2 => 3,
                                         3 => 4 /* d */, _ => 5, // e
                                     };

                                     return s;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int M(int x)
                                    {
                                        var s = x switch
                                                {
                                                    1 => 2, /* c */
                                                    2 => 3,
                                                    3 => 4 /* d */,
                                                    _ => 5, // e
                                                };

                                        return s;
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the requirement's third example, the other side: inside an interpolation of a non-verbatim interpolated string
    /// compiled with C# 10, the switch expression stays on its line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-060")]
    [Requirement("FMT-BREAK-044")]
    public void RequirementExampleSwitchExpressionInANonVerbatimInterpolationStaysOnItsLineInCSharp10()
    {
        const string input = """
                             class C
                             {
                                 string M(int x)
                                 {
                                     return $"a {x switch { 1 => "one", _ => "other" }} b";
                                 }
                             }
                             """;

        AssertRuleResult(input, null, CSharpParseOptions.Default.WithLanguageVersion(LanguageVersion.CSharp10));
    }

    /// <summary>
    /// Verifies the requirement's third example with C# 11: inside an interpolation of a non-verbatim interpolated string, the
    /// braces and the arms of the switch expression start their own lines
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-060")]
    [Requirement("FMT-BREAK-044")]
    public void RequirementExampleSwitchExpressionInANonVerbatimInterpolationGetsOneArmPerLineInCSharp11()
    {
        const string input = """
                             class C
                             {
                                 string M(int x)
                                 {
                                     return $"a {x switch { 1 => "one", _ => "other" }} b";
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    string M(int x)
                                    {
                                        return $"a {x switch
                                                    {
                                                        1 => "one",
                                                        _ => "other"
                                                    }} b";
                                    }
                                }
                                """;

        AssertRuleResult(input, expected, CSharpParseOptions.Default.WithLanguageVersion(LanguageVersion.CSharp11));
    }

    /// <summary>
    /// Verifies the example of FMT-BREAK-038 for switch expressions: a comma that starts a line between two arms moves behind
    /// the arm in front of it, a comment behind it goes with it, and the next arm starts its own line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-038")]
    [Requirement("FMT-BREAK-060")]
    public void RequirementExampleCommaThatStartsALineBetweenArmsMovesBehindTheArmInFrontOfIt()
    {
        const string input = """
                             class C
                             {
                                 int M(int x)
                                 {
                                     var s = x switch
                                     {
                                         1 => 2
                                         , 2 => 3
                                         , /* c */ _ => 4
                                     };

                                     return s;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int M(int x)
                                    {
                                        var s = x switch
                                                {
                                                    1 => 2,
                                                    2 => 3, /* c */
                                                    _ => 4
                                                };

                                        return s;
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a trailing comma that starts a line behind the last arm moves behind that arm and leaves no line that holds
    /// only the comma
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-038")]
    public void TrailingCommaThatStartsALineMovesBehindTheLastArm()
    {
        const string input = """
                             class C
                             {
                                 int M(int x)
                                 {
                                     var s = x switch
                                     {
                                         1 => 2,
                                         _ => 3
                                         ,
                                     };

                                     return s;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int M(int x)
                                    {
                                        var s = x switch
                                                {
                                                    1 => 2,
                                                    _ => 3,
                                                };

                                        return s;
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the arm behind an arm value that ends on a later line than it starts — a lambda with a block body, an
    /// object initializer, a multi-line raw string literal, a wrapped argument list, a cast lambda, and an argument list whose
    /// closing parenthesis is joined — starts the line behind the one on which that value ends
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-060")]
    public void ArmBehindAMultiLineArmValueStartsTheLineBehindIt()
    {
        const string input = """"
                             using System;

                             class P
                             {
                                 public int A { get; set; }
                             }

                             class C
                             {
                                 int Foo(int a, int b = 0)
                                 {
                                     return a;
                                 }

                                 object M(int x)
                                 {
                                     var a = x switch { 1 => () => { return 1; }, _ => null };
                                     var b = x switch { 1 => new P { A = 1 }, _ => null };
                                     var c = x switch
                                     {
                                         1 => """
                                             x
                                             """, _ => "y"
                                     };
                                     var d = x switch
                                     {
                                         1 => Foo(1,
                                             2), _ => 3
                                     };
                                     var e = x switch { 1 => (Func<int>)(() => { return 1; }), _ => null };
                                     var f = x switch
                                     {
                                         1 => Foo(1
                                             ), _ => 3
                                     };

                                     return a;
                                 }
                             }
                             """";
        const string expected = """"
                                using System;

                                class P
                                {
                                    public int A { get; set; }
                                }

                                class C
                                {
                                    int Foo(int a, int b = 0)
                                    {
                                        return a;
                                    }

                                    object M(int x)
                                    {
                                        var a = x switch
                                                {
                                                    1 => () =>
                                                         {
                                                             return 1;
                                                         },
                                                    _ => null
                                                };
                                        var b = x switch
                                                {
                                                    1 => new P
                                                         {
                                                             A = 1
                                                         },
                                                    _ => null
                                                };
                                        var c = x switch
                                                {
                                                    1 => """
                                                         x
                                                         """,
                                                    _ => "y"
                                                };
                                        var d = x switch
                                                {
                                                    1 => Foo(1,
                                                             2),
                                                    _ => 3
                                                };
                                        var e = x switch
                                                {
                                                    1 => (Func<int>)(() =>
                                                                     {
                                                                         return 1;
                                                                     }),
                                                    _ => null
                                                };
                                        var f = x switch
                                                {
                                                    1 => Foo(1),
                                                    _ => 3
                                                };

                                        return a;
                                    }
                                }
                                """";

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that both levels split when a switch expression in the <c>when</c> clause of an arm shares its line with the
    /// arms around it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-060")]
    public void SwitchExpressionInAWhenClauseGetsOneArmPerLineOnBothLevels()
    {
        const string input = """
                             class C
                             {
                                 int M(int x, int v)
                                 {
                                     var i = x switch { 1 when (v switch { 2 => true, _ => false }) => 1, _ => 2 };

                                     return i;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int M(int x, int v)
                                    {
                                        var i = x switch
                                                {
                                                    1 when (v switch
                                                            {
                                                                2 => true,
                                                                _ => false
                                                            }) => 1,
                                                    _ => 2
                                                };

                                        return i;
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a single arm with a trailing comma keeps the comma behind it, and that a switch expression without arms
    /// gets no line between its braces
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-060")]
    public void SingleArmWithATrailingCommaAndAnEmptySwitchExpression()
    {
        const string input = """
                             class C
                             {
                                 int M(int x)
                                 {
                                     var g = x switch { _ => 1, };
                                     int h = x switch { };

                                     return g + h;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int M(int x)
                                    {
                                        var g = x switch
                                                {
                                                    _ => 1,
                                                };
                                        int h = x switch
                                                {
                                                };

                                        return g + h;
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that arms that already start their own lines keep their layout
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-060")]
    public void ArmsOnLinesOfTheirOwnStayAsTheyAre()
    {
        const string input = """
                             class C
                             {
                                 int M(int x)
                                 {
                                     var s = x switch
                                             {
                                                 1 => 2,
                                                 2 => 3,
                                                 _ => 4,
                                             };

                                     return s;
                                 }
                             }
                             """;

        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that inside an interpolation of a verbatim interpolated string compiled with C# 10, and inside a single-line raw
    /// interpolated string, the arms start their own lines
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-060")]
    public void ArmsInsideAVerbatimAndARawInterpolationStartTheirOwnLines()
    {
        const string verbatimInput = """
                                     class C
                                     {
                                         string M(int x)
                                         {
                                             return $@"{x switch { 1 => "a", _ => "b" }}";
                                         }
                                     }
                                     """;
        const string verbatimExpected = """
                                        class C
                                        {
                                            string M(int x)
                                            {
                                                return $@"{x switch
                                                           {
                                                               1 => "a",
                                                               _ => "b"
                                                           }}";
                                            }
                                        }
                                        """;
        const string rawInput = """"
                                class C
                                {
                                    string M(int x)
                                    {
                                        return $"""{x switch { 1 => "a", _ => "b" }}""";
                                    }
                                }
                                """";
        const string rawExpected = """"
                                   class C
                                   {
                                       string M(int x)
                                       {
                                           return $"""{x switch
                                                       {
                                                           1 => "a",
                                                           _ => "b"
                                                       }}""";
                                       }
                                   }
                                   """";

        AssertRuleResult(verbatimInput, verbatimExpected, CSharpParseOptions.Default.WithLanguageVersion(LanguageVersion.CSharp10));
        AssertRuleResult(rawInput, rawExpected);
    }

    /// <summary>
    /// Verifies that arms that share a line inside an active conditional group start their own lines, while arms in disabled
    /// text stay as written
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-060")]
    public void ArmsInAnActiveConditionalGroupSplitWhileDisabledTextStaysAsWritten()
    {
        const string input = """
                             class C
                             {
                                 int M(int x)
                                 {
                                     var s = x switch
                                     {
                                         1 => 2,
                             #if !DEBUG
                                         2 => 3, 3 => 4,
                             #endif
                                         _ => 5
                                     };
                                     var t = x switch
                                     {
                                         1 => 2,
                             #if DEBUG
                                         2 => 3, 3 => 4,
                             #endif
                                         _ => 5
                                     };

                                     return s + t;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int M(int x)
                                    {
                                        var s = x switch
                                                {
                                                    1 => 2,
                                #if !DEBUG
                                                    2 => 3,
                                                    3 => 4,
                                #endif
                                                    _ => 5
                                                };
                                        var t = x switch
                                                {
                                                    1 => 2,
                                #if DEBUG
                                            2 => 3, 3 => 4,
                                #endif
                                                    _ => 5
                                                };

                                        return s + t;
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a <c>/** */</c> comment behind the comma of an arm reaches a layout that a second pass leaves unchanged.
    /// Only stability is asserted: whether a blank line belongs in front of such a comment is not decided here
    /// </summary>
    [TestMethod]
    public void MultiLineDocumentationCommentBehindTheCommaOfAnArmIsStable()
    {
        const string input = """
                             class C
                             {
                                 int M(int x)
                                 {
                                     var u = x switch { 1 => 2, /** c */ 2 => 3, _ => 5 };

                                     return u;
                                 }
                             }
                             """;

        AssertSecondPassIsStable(input);
    }

    /// <summary>
    /// Verifies that the arms of a switch expression that share a line start their own lines in an expression body, in the body
    /// of a lambda, and behind <c>yield return</c>
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-060")]
    public void ArmsStartTheirOwnLinesInAnExpressionBodyALambdaBodyAndAYieldReturn()
    {
        const string input = """
                             using System;
                             using System.Collections.Generic;

                             class C
                             {
                                 int P(int x) => x switch { 1 => 2, _ => 3 };

                                 IEnumerable<int> Q(int x)
                                 {
                                     Func<int, int> f = y => y switch { 1 => 2, _ => 3 };

                                     yield return x switch { 1 => 2, _ => 3 };
                                 }
                             }
                             """;
        const string expected = """
                                using System;
                                using System.Collections.Generic;

                                class C
                                {
                                    int P(int x)
                                    {
                                        return x switch
                                               {
                                                   1 => 2,
                                                   _ => 3
                                               };
                                    }

                                    IEnumerable<int> Q(int x)
                                    {
                                        Func<int, int> f = y => y switch
                                                                {
                                                                    1 => 2,
                                                                    _ => 3
                                                                };

                                        yield return x switch
                                                     {
                                                         1 => 2,
                                                         _ => 3
                                                     };
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    #endregion // Tests
}