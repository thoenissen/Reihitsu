using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.Spacing;

/// <summary>
/// Full-pipeline tests for the space in front of the <c>switch</c> keyword of a switch expression: one space, whatever token ends
/// the governing expression, also behind a range's <c>..</c>, while the <c>switch</c> of a statement is not this rule's
/// </summary>
[TestClass]
public class SwitchExpressionKeywordSpacingTests : FormatterTestsBase
{
    #region Tests

    /// <summary>
    /// Verifies the first specification example: <c>switch</c> behind the <c>)</c> of an invocation and the <c>]</c> of an element
    /// access gets one space
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-039")]
    public void SpecExampleSwitchBehindAParenthesisOrABracketGetsOneSpace()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int N(int x)
                                 {
                                     return x;
                                 }

                                 int M(int a, int[] arr)
                                 {
                                     var w = N(a)switch { 1 => 2, _ => 3 };

                                     return arr[0]switch { 1 => 2, _ => w };
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int N(int x)
                                    {
                                        return x;
                                    }

                                    int M(int a, int[] arr)
                                    {
                                        var w = N(a) switch
                                                {
                                                    1 => 2,
                                                    _ => 3
                                                };

                                        return arr[0] switch
                                               {
                                                   1 => 2,
                                                   _ => w
                                               };
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the second specification example: <c>switch</c> behind every other token that can end the governing expression
    /// gets one space, also behind a range's <c>..</c>
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-039")]
    public void SpecExampleSwitchBehindEveryTokenThatEndsTheExpressionGetsOneSpace()
    {
        // Arrange
        const string input = """"
                             using System;

                             class C
                             {
                                 int N(int x)
                                 {
                                     return x;
                                 }

                                 void M(int i, string s, int[] arr, Range r)
                                 {
                                     var a = N(i)switch { _ => 1 };
                                     var b = arr[0]switch { _ => 1 };
                                     var c = "x"switch { _ => 1 };
                                     var d = $"x"switch { _ => 1 };
                                     var e = """x"""switch { _ => 1 };
                                     var f = 'c'switch { _ => 1 };
                                     var g = 1.5switch { _ => 1 };
                                     var h = s!switch { _ => 1 };
                                     var j = i++switch { _ => 1 };
                                     var k = i--switch { _ => 1 };
                                     var l = new[] { 1 }switch { _ => 1 };
                                     var m = i switch { _ => 1 }switch { _ => 1 };
                                     var n = r.End..switch { _ => 1 };
                                 }
                             }
                             """";
        const string expected = """"
                                using System;

                                class C
                                {
                                    int N(int x)
                                    {
                                        return x;
                                    }

                                    void M(int i, string s, int[] arr, Range r)
                                    {
                                        var a = N(i) switch
                                                {
                                                    _ => 1
                                                };
                                        var b = arr[0] switch
                                                {
                                                    _ => 1
                                                };
                                        var c = "x" switch
                                                {
                                                    _ => 1
                                                };
                                        var d = $"x" switch
                                                {
                                                    _ => 1
                                                };
                                        var e = """x""" switch
                                                {
                                                    _ => 1
                                                };
                                        var f = 'c' switch
                                                {
                                                    _ => 1
                                                };
                                        var g = 1.5 switch
                                                {
                                                    _ => 1
                                                };
                                        var h = s! switch
                                                {
                                                    _ => 1
                                                };
                                        var j = i++ switch
                                                {
                                                    _ => 1
                                                };
                                        var k = i-- switch
                                                {
                                                    _ => 1
                                                };
                                        var l = new[] { 1 } switch
                                                {
                                                    _ => 1
                                                };
                                        var m = i switch
                                                {
                                                    _ => 1
                                                } switch
                                                {
                                                    _ => 1
                                                };
                                        var n = r.End.. switch
                                                {
                                                    _ => 1
                                                };
                                    }
                                }
                                """";

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the governing expressions the specification examples do not show: a parenthesized expression, a tuple, a
    /// verbatim string, and a run of spaces behind an identifier each give one space in front
    /// of <c>switch</c>, and a range's <c>..</c> keeps the space in front of <c>switch</c> while losing the one in front of it
    /// </summary>
    /// <param name="value">The governing expression and <c>switch</c>, written without the space</param>
    /// <param name="spaced">The same text with the space</param>
    [TestMethod]
    [Requirement("FMT-SPACE-039")]
    [DataRow("(i)switch", "(i) switch", DisplayName = "Parenthesized expression")]
    [DataRow("(i, i)switch", "(i, i) switch", DisplayName = "Tuple")]
    [DataRow("@\"x\"switch", "@\"x\" switch", DisplayName = "Verbatim string")]
    [DataRow("i   switch", "i switch", DisplayName = "Run of spaces behind an identifier")]
    [DataRow("r.End  ..  switch", "r.End.. switch", DisplayName = "Range without a right operand")]
    public void SwitchBehindTheGoverningExpressionGetsOneSpace(string value, string spaced)
    {
        AssertRuleResult(WrapInMethod($"        var a = {value} {{ _ => 1 }};"),
                         WrapInMethod($"        var a = {spaced}\n                {{\n                    _ => 1\n                }};"));
    }

    /// <summary>
    /// Verifies that <c>switch</c> behind the <c>}</c> of an anonymous object, which the line-break phase puts on a line of its
    /// own, gets one space
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-039")]
    public void SwitchBehindAnAnonymousObjectGetsOneSpace()
    {
        AssertRuleResult(WrapInMethod("        var a = new { A = 1 }switch { _ => 1 };"),
                         WrapInMethod("        var a = new\n                {\n                    A = 1\n                } switch\n                {\n                    _ => 1\n                };"));
    }

    /// <summary>
    /// Verifies the parents of a switch expression besides a local's value: an argument, a lambda body, an arm of another switch
    /// expression, and an expression body each give one space in front of <c>switch</c>
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-039")]
    public void SwitchExpressionsInEveryParentGetOneSpace()
    {
        // Arrange
        const string input = """
                             using System;

                             class C
                             {
                                 int P => N(1)switch { _ => 1 };

                                 int N(int x)
                                 {
                                     Func<int, int> f = y => N(y)switch { _ => 2 };

                                     return N(x switch { _ => N(x)switch { _ => 3 } });
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                class C
                                {
                                    int P => N(1) switch
                                             {
                                                 _ => 1
                                             };

                                    int N(int x)
                                    {
                                        Func<int, int> f = y => N(y) switch
                                                                {
                                                                    _ => 2
                                                                };

                                        return N(x switch
                                                 {
                                                     _ => N(x) switch
                                                          {
                                                              _ => 3
                                                          }
                                                 });
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a comment that touches the governing expression gets one space there and <c>switch</c> follows it after
    /// one space, and that a delimited documentation comment <c>switch</c> carries keeps the whitespace in front of it and
    /// gets one space behind it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-039")]
    [Requirement("FMT-SPACE-013")]
    [Requirement("FMT-SPACE-014")]
    [Requirement("FMT-SPACE-046")]
    public void CommentInFrontOfSwitchKeepsItsPlace()
    {
        AssertRuleResult(WrapInMethod("        var a = N(i)/* c */switch { _ => 1 };\n        var b = N(i) /** d */switch { _ => 1 };"),
                         WrapInMethod("        var a = N(i) /* c */ switch\n                {\n                    _ => 1\n                };\n        var b = N(i) /** d */ switch\n                {\n                    _ => 1\n                };"));
    }

    /// <summary>
    /// Verifies that a directive between the governing expression and <c>switch</c> keeps the line break in the gap: the rule
    /// decides only a gap on one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-001")]
    public void DirectiveInFrontOfSwitchKeepsItsLineBreak()
    {
        AssertLineBreakIsKept(WrapInMethod("        var a = N(i)\n#if DEBUG\n#endif\n            switch { _ => 1 };"), "#endif", "switch");
    }

    /// <summary>
    /// Wraps statements in a method of a class with the parameters and the helper the statements use
    /// </summary>
    /// <param name="statements">The statements, indented by eight spaces</param>
    /// <returns>The source text</returns>
    private static string WrapInMethod(string statements)
    {
        return $"using System;\n\nclass C\n{{\n    int N(int x)\n    {{\n        return x;\n    }}\n\n    void M(int i, Range r)\n    {{\n{statements}\n    }}\n}}";
    }

    #endregion // Tests
}