using Microsoft.CodeAnalysis.CSharp;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.Spacing;

/// <summary>
/// Full-pipeline tests for the space behind an opening brace with code behind it on its line: one space, whatever construct the
/// brace opens and whatever token follows, so that a pair of braces on one line is spaced on both sides, while the braces of an
/// interpolation, a brace in front of a semicolon, and a brace with a line break behind it are not this rule's
/// </summary>
[TestClass]
public class OpeningBraceSpacingTests : FormatterTestsBase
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
    /// Verifies the specification example: with C# 10, a block, an anonymous object, and a switch expression that stay on one
    /// line get one space behind their opening brace, also a brace the formatter inserts, while a brace in front of a semicolon
    /// and an interpolation's own brace do not
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-037")]
    public void SpecExampleBracesInAOneLineInterpolationAreSpacedInCSharp10()
    {
        // Arrange
        const string input = """
                             using System;

                             class C
                             {
                                 static int N(Action f)
                                 {
                                     return 1;
                                 }

                                 void M(int i)
                                 {
                                     var a = $"{N(() => { if (i > 0) i++; })}";
                                     var b = $"{new {X = 1 }.X}";
                                     var c = $"{i switch {1 => 2, _ => 3 }}";
                                     var d = $"{N(delegate {i++; })}";
                                     var e = $"{N(() => { ; })}";
                                     var f = $"{N(() => {})}";
                                     var g = $"{i}";
                                     var h = $"{ i}";
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                class C
                                {
                                    static int N(Action f)
                                    {
                                        return 1;
                                    }

                                    void M(int i)
                                    {
                                        var a = $"{N(() => { if (i > 0) { i++; } })}";
                                        var b = $"{new { X = 1 }.X}";
                                        var c = $"{i switch { 1 => 2, _ => 3 }}";
                                        var d = $"{N(delegate { i++; })}";
                                        var e = $"{N(() => {; })}";
                                        var f = $"{N(() => { })}";
                                        var g = $"{i}";
                                        var h = $"{ i}";
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected, new CSharpParseOptions(LanguageVersion.CSharp10));
    }

    /// <summary>
    /// Verifies that the same code gets its line breaks with C# 11, where the line-break phase may write them, so that no brace
    /// has code behind it on its line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-037")]
    [Requirement("FMT-SPACE-001")]
    public void BracesInAnInterpolationEndTheirLinesInCSharp11()
    {
        // Arrange
        const string input = """
                             using System;

                             class C
                             {
                                 static int N(Action f)
                                 {
                                     return 1;
                                 }

                                 void M(int i)
                                 {
                                     var a = $"{N(() => { if (i > 0) i++; })}";
                                     var b = $"{new {X = 1 }.X}";
                                     var c = $"{i switch {1 => 2, _ => 3 }}";
                                     var d = $"{N(delegate {i++; })}";
                                     var e = $"{N(() => { ; })}";
                                     var f = $"{N(() => {})}";
                                     var g = $"{i}";
                                     var h = $"{ i}";
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                class C
                                {
                                    static int N(Action f)
                                    {
                                        return 1;
                                    }

                                    void M(int i)
                                    {
                                        var a = $"{N(() =>
                                                     {
                                                         if (i > 0)
                                                         {
                                                             i++;
                                                         }
                                                     })}";
                                        var b = $"{new
                                                   {
                                                       X = 1
                                                   }.X}";
                                        var c = $"{i switch
                                                   {
                                                       1 => 2,
                                                       _ => 3
                                                   }}";
                                        var d = $"{N(delegate
                                                     {
                                                         i++;
                                                     })}";
                                        var e = $"{N(() =>
                                                     {
                                                         ;
                                                     })}";
                                        var f = $"{N(() =>
                                                     {
                                                     })}";
                                        var g = $"{i}";
                                        var h = $"{ i}";
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected, new CSharpParseOptions(LanguageVersion.CSharp11));
    }

    /// <summary>
    /// Verifies that the brace of a block, a statement, or a function body that stays on one line in an interpolation with C# 10
    /// gets one space behind it
    /// </summary>
    /// <param name="statement">The statements of the lambda in the interpolation</param>
    /// <param name="spaced">The statements the formatter writes</param>
    [TestMethod]
    [DataRow("{i++; }", "{ i++; }", DisplayName = "Block")]
    [DataRow("for (;;) {i++; }", "for (;;) { i++; }", DisplayName = "for body")]
    [DataRow("try {i++; } catch {i++; } finally {i++; }", "try { i++; } catch { i++; } finally { i++; }", DisplayName = "try, catch, and finally bodies")]
    [DataRow("checked {i++; }", "checked { i++; }", DisplayName = "checked statement")]
    [DataRow("switch (i) {case 1: break; }", "switch (i) { case 1: break; }", DisplayName = "switch statement")]
    [DataRow("int G() {return 1; }", "int G() { return 1; }", DisplayName = "Local function body")]
    [DataRow("Action a = () => {i++; };", "Action a = () => { i++; };", DisplayName = "Lambda body")]
    [DataRow("Action a = delegate {i++; };", "Action a = delegate { i++; };", DisplayName = "Anonymous method body")]
    [Requirement("FMT-SPACE-037")]
    public void BraceOfABlockOrStatementInAOneLineInterpolationIsSpaced(string statement, string spaced)
    {
        AssertRuleResult(WrapInInterpolation(statement), WrapInInterpolation(spaced), new CSharpParseOptions(LanguageVersion.CSharp10));
    }

    /// <summary>
    /// Verifies that the brace of an anonymous object or a switch expression that stays on one line in an interpolation with C#
    /// 10 gets one space behind it
    /// </summary>
    /// <param name="statement">The statements of the lambda in the interpolation</param>
    /// <param name="spaced">The statements the formatter writes</param>
    [TestMethod]
    [DataRow("var a = new {X = 1, Y = new {Z = 2 } };", "var a = new { X = 1, Y = new { Z = 2 } };", DisplayName = "Nested anonymous objects")]
    [DataRow("var a = i switch {1 => 2, _ => 3 };", "var a = i switch { 1 => 2, _ => 3 };", DisplayName = "Switch expression")]
    [Requirement("FMT-SPACE-037")]
    public void BraceOfAnExpressionInAOneLineInterpolationIsSpaced(string statement, string spaced)
    {
        AssertRuleResult(WrapInInterpolation(statement), WrapInInterpolation(spaced), new CSharpParseOptions(LanguageVersion.CSharp10));
    }

    /// <summary>
    /// Verifies that a brace that stays on one line in an interpolation with C# 10 gets exactly one space behind it, whatever
    /// whitespace or token stands behind it
    /// </summary>
    /// <param name="statement">The statements of the lambda in the interpolation</param>
    /// <param name="spaced">The statements the formatter writes</param>
    [TestMethod]
    [DataRow("{    i++; }", "{ i++; }", DisplayName = "Run of spaces")]
    [DataRow("{(i, i) = (1, 2); }", "{ (i, i) = (1, 2); }", DisplayName = "Parenthesis behind the brace")]
    [DataRow("{++i; }", "{ ++i; }", DisplayName = "Prefix operator behind the brace")]
    [DataRow("{{i++; } }", "{ { i++; } }", DisplayName = "Two braces next to each other")]
    [Requirement("FMT-SPACE-037")]
    public void BraceInAOneLineInterpolationIsSpacedWhateverStandsBehindIt(string statement, string spaced)
    {
        AssertRuleResult(WrapInInterpolation(statement), WrapInInterpolation(spaced), new CSharpParseOptions(LanguageVersion.CSharp10));
    }

    /// <summary>
    /// Verifies that a brace the formatter inserts around an embedded statement, or for the body of a local function, in an
    /// interpolation with C# 10 gets one space behind it
    /// </summary>
    /// <param name="statement">The statements of the lambda in the interpolation</param>
    /// <param name="spaced">The statements the formatter writes</param>
    [TestMethod]
    [DataRow("while (i > 0) i++;", "while (i > 0) { i++; }", DisplayName = "while")]
    [DataRow("foreach (var x in a) i++;", "foreach (var x in a) { i++; }", DisplayName = "foreach")]
    [DataRow("for (;;) i++;", "for (;;) { i++; }", DisplayName = "for")]
    [DataRow("do i++; while (i > 0);", "do { i++; }while (i > 0);", DisplayName = "do")]
    [DataRow("lock (a) i++;", "lock (a) { i++; }", DisplayName = "lock")]
    [DataRow("using (d) i++;", "using (d) { i++; }", DisplayName = "using")]
    [DataRow("if (i > 0) i++; else i--;", "if (i > 0) { i++; }else { i--; }", DisplayName = "if and else")]
    [DataRow("int G() => 1;", "int G() { return 1; }", DisplayName = "Expression-bodied local function")]
    [Requirement("FMT-SPACE-037")]
    public void InsertedBraceInAOneLineInterpolationIsSpaced(string statement, string spaced)
    {
        AssertRuleResult(WrapInInterpolation(statement), WrapInInterpolation(spaced), new CSharpParseOptions(LanguageVersion.CSharp10));
    }

    /// <summary>
    /// Verifies that a brace in front of a semicolon or a closing brace in an interpolation with C# 10 keeps the spacing of the
    /// token behind it
    /// </summary>
    /// <param name="statement">The statements of the lambda in the interpolation</param>
    /// <param name="spaced">The statements the formatter writes</param>
    [TestMethod]
    [DataRow("{; }", "{; }", DisplayName = "Semicolon")]
    [DataRow("{ ; }", "{; }", DisplayName = "Space in front of a semicolon")]
    [DataRow("{; ; }", "{;; }", DisplayName = "Two semicolons")]
    [DataRow("{}", "{ }", DisplayName = "Empty block")]
    [DataRow("{ }", "{ }", DisplayName = "Empty block with a space")]
    [Requirement("FMT-SPACE-037")]
    [Requirement("FMT-SPACE-004")]
    [Requirement("FMT-SPACE-009")]
    public void BraceInFrontOfASemicolonOrAClosingBraceIsNotSpacedByThisRule(string statement, string spaced)
    {
        AssertRuleResult(WrapInInterpolation(statement), WrapInInterpolation(spaced), new CSharpParseOptions(LanguageVersion.CSharp10));
    }

    /// <summary>
    /// Verifies that a comment behind the brace of a block in an interpolation with C# 10 is set off by one space, and that one
    /// space follows a delimited documentation comment the first statement carries
    /// </summary>
    /// <param name="statement">The statements of the lambda in the interpolation</param>
    /// <param name="spaced">The statements the formatter writes</param>
    [TestMethod]
    [DataRow("{/* c */i++; }", "{ /* c */ i++; }", DisplayName = "Comment")]
    [DataRow("{ /** d */   i++; }", "{ /** d */ i++; }", DisplayName = "Documentation comment")]
    [Requirement("FMT-SPACE-037")]
    [Requirement("FMT-SPACE-046")]
    public void CommentBehindTheBraceOfABlockKeepsItsPlace(string statement, string spaced)
    {
        AssertRuleResult(WrapInInterpolation(statement), WrapInInterpolation(spaced), new CSharpParseOptions(LanguageVersion.CSharp10));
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

    /// <summary>
    /// Wraps statements in a lambda in a one-line interpolation
    /// </summary>
    /// <param name="statements">The statements, on one line</param>
    /// <returns>The source text</returns>
    private static string WrapInInterpolation(string statements)
    {
        return $$"""
                 using System;

                 class C
                 {
                     static int N(Action f)
                     {
                         return 1;
                     }

                     string M(int i, int[] a, IDisposable d)
                     {
                         return $"{N(() => { {{statements}} })}";
                     }
                 }
                 """;
    }

    #endregion // Tests
}