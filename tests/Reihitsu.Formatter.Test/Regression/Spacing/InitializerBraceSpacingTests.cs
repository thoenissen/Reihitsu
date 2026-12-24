using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.Spacing;

/// <summary>
/// Full-pipeline tests for the space behind the opening brace of an initializer or a property pattern written on one line: one
/// space, whatever token follows, so that a one-line initializer is spaced on both sides, while the braces of an interpolation
/// and a brace with a line break behind it are not this rule's
/// </summary>
[TestClass]
public class InitializerBraceSpacingTests : FormatterTestsBase
{
    #region Tests

    /// <summary>
    /// Verifies the specification example: every kind of one-line initializer and property pattern gets one space behind its
    /// opening brace, and an empty pair keeps its one space
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-037")]
    public void SpecExampleInitializersAndPropertyPatternsAreSpacedOnBothSides()
    {
        // Arrange
        const string input = """
                             using System.Collections.Generic;

                             class P
                             {
                                 public int X { get; set; }
                             }

                             class C
                             {
                                 void M(object o, P t)
                                 {
                                     var a = new int[] {1, 2};
                                     var b = new byte[]{1,2};
                                     var c = new[]{1,2};
                                     int[] d = {1, 2 };
                                     System.Span<int> e = stackalloc int[] {1, 2};
                                     var f = new Dictionary<int, int>
                                             {
                                                 {1, 2}
                                             };
                                     var p = o is P{X:1};
                                     var q = t is {X: 1} r;
                                     var s = new int[] {};
                                 }
                             }
                             """;
        const string expected = """
                                using System.Collections.Generic;

                                class P
                                {
                                    public int X { get; set; }
                                }

                                class C
                                {
                                    void M(object o, P t)
                                    {
                                        var a = new int[] { 1, 2 };
                                        var b = new byte[] { 1, 2 };
                                        var c = new[] { 1, 2 };
                                        int[] d = { 1, 2 };
                                        System.Span<int> e = stackalloc int[] { 1, 2 };
                                        var f = new Dictionary<int, int>
                                                {
                                                    { 1, 2 }
                                                };
                                        var p = o is P { X: 1 };
                                        var q = t is { X: 1 } r;
                                        var s = new int[] { };
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the tokens behind the opening brace that the specification example does not show: a prefix operator, a
    /// parenthesis, a string literal, a nested initializer's brace, and a run of spaces each get one space; behind an implicitly
    /// typed <c>stackalloc</c>, the gap in front of its <c>[</c> is the one space of the prefix keyword (FMT-SPACE-024)
    /// </summary>
    /// <param name="statement">The statement, written without the space</param>
    /// <param name="spaced">The statement with the space</param>
    [TestMethod]
    [Requirement("FMT-SPACE-037")]
    [DataRow("        var a = new[] {-1, 2};", "        var a = new[] { -1, 2 };", DisplayName = "Unary minus")]
    [DataRow("        var b = new[] {!c};", "        var b = new[] { !c };", DisplayName = "Logical negation")]
    [DataRow("        var d = new[] {(1, 2)};", "        var d = new[] { (1, 2) };", DisplayName = "Tuple")]
    [DataRow("        var e = new[] {\"x\"};", "        var e = new[] { \"x\" };", DisplayName = "String literal")]
    [DataRow("        var f = new int[,] {{1}, {2}};", "        var f = new int[,] { { 1 }, { 2 } };", DisplayName = "Nested element initializers")]
    [DataRow("        var g = new[] {new[] {1}};", "        var g = new[] { new[] { 1 } };", DisplayName = "Nested array creation")]
    [DataRow("        var h = new[] {    1};", "        var h = new[] { 1 };", DisplayName = "Run of spaces")]
    [DataRow("        System.Span<int> k = stackalloc[] {1, 2};", "        System.Span<int> k = stackalloc [] { 1, 2 };", DisplayName = "Implicitly typed stackalloc")]
    public void TokenBehindTheOpeningBraceGetsOneSpace(string statement, string spaced)
    {
        AssertRuleResult(WrapInMethod(statement), WrapInMethod(spaced));
    }

    /// <summary>
    /// Verifies the property patterns the specification example does not show: a nested property pattern, one with a type and a
    /// designation, one in a <c>case</c> label, one in a switch-expression arm, and one combined with another pattern
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-037")]
    public void PropertyPatternsInEveryPlaceAreSpacedOnBothSides()
    {
        // Arrange
        const string input = """
                             class P
                             {
                                 public int X { get; set; }

                                 public P Q { get; set; }
                             }

                             class C
                             {
                                 int M(object o)
                                 {
                                     var a = o is P {Q: {X: 1}};
                                     var b = o is P {X: > 0} p && p.X < 3;
                                     var c = o is not P{X: 0} and {};

                                     switch (o)
                                     {
                                         case P {X: 2}:
                                             return 2;
                                     }

                                     return o switch
                                            {
                                                P {X: 3} => 3,
                                                _ => 0
                                            };
                                 }
                             }
                             """;
        const string expected = """
                                class P
                                {
                                    public int X { get; set; }

                                    public P Q { get; set; }
                                }

                                class C
                                {
                                    int M(object o)
                                    {
                                        var a = o is P { Q: { X: 1 } };
                                        var b = o is P { X: > 0 } p && p.X < 3;
                                        var c = o is not P { X: 0 } and { };

                                        switch (o)
                                        {
                                            case P { X: 2 }:
                                                return 2;
                                        }

                                        return o switch
                                               {
                                                   P { X: 3 } => 3,
                                                   _ => 0
                                               };
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the parents of an initializer besides a local's value: a field initializer, an attribute argument, an argument, a
    /// lambda body, a <c>return</c>, and an interpolation hole, whose own braces keep the author's gap
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-037")]
    public void InitializersInEveryParentAreSpaced()
    {
        // Arrange
        const string input = """
                             using System;

                             class AAttribute : Attribute
                             {
                                 public AAttribute(int[] a)
                                 {
                                 }
                             }

                             class C
                             {
                                 int[] _f = {1, 2};

                                 [A(new[] {1})]
                                 int[] M(int[] arr)
                                 {
                                     M(new[] {3});
                                     Func<int[]> l = () => new[] {4};
                                     var s = $"{new[] {5}[0]}{arr[0]}";

                                     return new[] {6};
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                class AAttribute : Attribute
                                {
                                    public AAttribute(int[] a)
                                    {
                                    }
                                }

                                class C
                                {
                                    int[] _f = { 1, 2 };

                                    [A(new[] { 1 })]
                                    int[] M(int[] arr)
                                    {
                                        M(new[] { 3 });

                                        Func<int[]> l = () => new[] { 4 };
                                        var s = $"{new[] { 5 }[0]}{arr[0]}";

                                        return new[] { 6 };
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a comment that touches the opening brace gets one space there and the first element follows it after one
    /// space, and that a delimited documentation comment the first element carries keeps the whitespace in front of it and
    /// gets one space behind it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-037")]
    [Requirement("FMT-SPACE-013")]
    [Requirement("FMT-SPACE-014")]
    [Requirement("FMT-SPACE-046")]
    public void CommentBehindTheOpeningBraceKeepsItsPlace()
    {
        AssertRuleResult(WrapInMethod("        var a = new[] {/* c */1, 2};\n        var b = new[] { /** d */1, 2};"),
                         WrapInMethod("        var a = new[] { /* c */ 1, 2 };\n        var b = new[] { /** d */ 1, 2 };"));
    }

    /// <summary>
    /// Verifies the other side of the one-line condition: an initializer whose elements the line-break phase puts on lines of
    /// their own, and one with a directive behind its opening brace, get no space behind the brace, which ends its line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-037")]
    [Requirement("FMT-SPACE-001")]
    public void OpeningBraceWithALineBreakBehindItIsNotSpaced()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                     var a = new int[] {1,
                                         2};
                                     var b = new int[] {
                             #pragma warning disable CS0168
                                         1, 2};
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M()
                                    {
                                        var a = new int[]
                                                {
                                                    1,
                                                    2
                                                };
                                        var b = new int[]
                                                {
                                #pragma warning disable CS0168
                                                    1, 2
                                                };
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Wraps statements in a method of a class with the parameters the statements use
    /// </summary>
    /// <param name="statements">The statements, indented by eight spaces</param>
    /// <returns>The source text</returns>
    private static string WrapInMethod(string statements)
    {
        return $"class C\n{{\n    void M(bool c)\n    {{\n{statements}\n    }}\n}}";
    }

    #endregion // Tests
}