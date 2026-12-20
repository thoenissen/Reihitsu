using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.Spacing;

/// <summary>
/// Full-pipeline tests for the whitespace on both sides of the <c>..</c> of a range expression: none, whichever operands are
/// written and wherever the range stands, while the <c>..</c> of a spread element and of a slice pattern keeps the author's gap
/// </summary>
[TestClass]
public class RangeOperatorSpacingTests : FormatterTestsBase
{
    #region Tests

    /// <summary>
    /// Verifies the specification example: a range loses the whitespace on both sides of its <c>..</c>, whichever operands it has,
    /// while a spread element and a slice pattern keep their space
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-040")]
    public void SpecExampleRangeOperatorIsTight()
    {
        // Arrange
        const string input = """
                             using System.Collections.Generic;

                             class C
                             {
                                 void M(string s, string text, int from, int to, int[] arr, List<int> items)
                                 {
                                     var a = s[ .. 1];
                                     var b = text[from .. to];
                                     var c = s[^1 ..];
                                     var d = s[.. ^1];
                                     var e = arr[0 .. 2];
                                     List<int> f = [.. items];
                                     var g = arr is [1, .. var rest];
                                 }
                             }
                             """;
        const string expected = """
                                using System.Collections.Generic;

                                class C
                                {
                                    void M(string s, string text, int from, int to, int[] arr, List<int> items)
                                    {
                                        var a = s[..1];
                                        var b = text[from..to];
                                        var c = s[^1..];
                                        var d = s[..^1];
                                        var e = arr[0..2];
                                        List<int> f = [.. items];
                                        var g = arr is [1, .. var rest];
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the operands and parents the specification example does not show: a range without operands, a negated right
    /// operand, a postfix operand, a range outside an element access, a range as an argument, and a range as an element of a
    /// collection expression next to a spread element, which keeps its gap
    /// </summary>
    /// <param name="statement">The statement, written with the whitespace</param>
    /// <param name="tight">The statement without the whitespace around the range operator</param>
    [TestMethod]
    [Requirement("FMT-SPACE-040")]
    [DataRow("        Range a = .. ;", "        Range a = ..;", DisplayName = "No operands")]
    [DataRow("        Range b = i .. -i;", "        Range b = i..-i;", DisplayName = "Negated right operand")]
    [DataRow("        Range c = ^1 .. ^0;", "        Range c = ^1..^0;", DisplayName = "Index operands")]
    [DataRow("        var d = arr[i++ .. i];", "        var d = arr[i++..i];", DisplayName = "Postfix left operand")]
    [DataRow("        Range e = i  ..  2;", "        Range e = i..2;", DisplayName = "Runs of spaces")]
    [DataRow("        Use(i .. 2);", "        Use(i..2);", DisplayName = "Argument")]
    [DataRow("        Range[] f = [i .. 2, .. rs, ..rs];", "        Range[] f = [i..2, .. rs, ..rs];", DisplayName = "Collection element next to spreads")]
    [DataRow("        var g = arr[(i .. 2).End];", "        var g = arr[(i..2).End];", DisplayName = "Parenthesized range")]
    public void RangeOperatorLosesTheWhitespaceOnBothSides(string statement, string tight)
    {
        AssertRuleResult(WrapInMethod(statement), WrapInMethod(tight));
    }

    /// <summary>
    /// Verifies the other side of the rule: the <c>..</c> of a slice pattern without a subpattern and of a spread element keep the
    /// author's gap, collapsed
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-040")]
    public void SpreadAndSlicePatternKeepTheirGap()
    {
        AssertRuleResult(WrapInMethod("        var a = arr is [.., 1];\n        var b = arr is [1, ..var rest];\n        int[] c = [..arr, .. arr];"));
    }

    /// <summary>
    /// Verifies that a comment the left operand or the <c>..</c> carries keeps its place and the token behind it follows without a
    /// space
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-040")]
    [Requirement("FMT-SPACE-013")]
    public void CommentNextToTheRangeOperatorKeepsItsPlace()
    {
        AssertRuleResult(WrapInMethod("        var a = arr[1 /* c */ .. 2];\n        var b = arr[1.. /* d */ 2];"),
                         WrapInMethod("        var a = arr[1 /* c */..2];\n        var b = arr[1.. /* d */2];"));
    }

    /// <summary>
    /// Verifies the second specification example: a spread element whose operand is a range keeps its own gap, collapsed, while
    /// the range's own gap behind its <c>..</c> and around a <c>..</c> between two operands is removed
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-040")]
    public void SpecExampleSpreadOfARangeKeepsItsGap()
    {
        // Arrange
        const string input = """
                             using System;
                             using System.Collections.Generic;

                             static class RangeEnumeration
                             {
                                 public static IEnumerator<int> GetEnumerator(this Range range)
                                 {
                                     for (var i = range.Start.Value; i < range.End.Value; i++)
                                     {
                                         yield return i;
                                     }
                                 }
                             }

                             class C
                             {
                                 void M(int n)
                                 {
                                     List<int> a = [.. ..5];
                                     List<int> b = [..  .. n];
                                     List<int> c = [.. 1 .. n];
                                 }
                             }
                             """;
        const string expected = """
                                using System;
                                using System.Collections.Generic;

                                static class RangeEnumeration
                                {
                                    public static IEnumerator<int> GetEnumerator(this Range range)
                                    {
                                        for (var i = range.Start.Value; i < range.End.Value; i++)
                                        {
                                            yield return i;
                                        }
                                    }
                                }

                                class C
                                {
                                    void M(int n)
                                    {
                                        List<int> a = [.. ..5];
                                        List<int> b = [.. ..n];
                                        List<int> c = [.. 1..n];
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies both sides of the boundary the rule states for a spread element in front of a range: when the token in front of
    /// the range's <c>..</c> is the spread's <c>..</c>, the gap keeps the author's spacing, collapsed; when it is the range's left
    /// operand, the gap is removed. The range's own gap behind its <c>..</c> is removed in both cases
    /// </summary>
    /// <param name="statement">The statement as written</param>
    /// <param name="formatted">The statement as formatted</param>
    [TestMethod]
    [Requirement("FMT-SPACE-040")]
    [DataRow("        List<int> a = [.. ..5];", "        List<int> a = [.. ..5];", DisplayName = "One space behind the spread stays")]
    [DataRow("        List<int> b = [..   ..n];", "        List<int> b = [.. ..n];", DisplayName = "Run of spaces behind the spread collapses")]
    [DataRow("        List<int> c = [..\t.. n];", "        List<int> c = [.. ..n];", DisplayName = "Tab behind the spread collapses")]
    [DataRow("        List<int> d = [.. ..^1];", "        List<int> d = [.. ..^1];", DisplayName = "Index right operand")]
    [DataRow("        List<int> e = [1, ..  .. n, 2];", "        List<int> e = [1, .. ..n, 2];", DisplayName = "Between other elements")]
    [DataRow("        List<int> f = [.. 1 .. n];", "        List<int> f = [.. 1..n];", DisplayName = "Left operand in front of the range")]
    [DataRow("        List<int> g = [..1 .. n];", "        List<int> g = [..1..n];", DisplayName = "Spread written tight in front of a left operand")]
    [DataRow("        List<int> h = [.. 1 ..];", "        List<int> h = [.. 1..];", DisplayName = "Range without a right operand")]
    public void SpreadInFrontOfARangeKeepsItsGap(string statement, string formatted)
    {
        AssertRuleResult(WrapInSpreadMethod(statement), WrapInSpreadMethod(formatted));
    }

    /// <summary>
    /// Verifies that a comment between a spread's <c>..</c> and a range's <c>..</c> keeps its place and the spread's gap stays as
    /// written on both sides of it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-040")]
    [Requirement("FMT-SPACE-013")]
    public void CommentBetweenASpreadAndARangeKeepsItsGap()
    {
        AssertRuleResult(WrapInSpreadMethod("        List<int> a = [.. /* c */ ..n];"));
    }

    /// <summary>
    /// Verifies that a line break, and a directive, between a spread's <c>..</c> and a range's <c>..</c> is kept and no gap is
    /// joined between the two <c>..</c> tokens
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-001")]
    public void LineBreakBetweenASpreadAndARangeIsKept()
    {
        // Arrange
        const string input = "        List<int> a = [..\n..n];\n        List<int> d = [..\n#if DEBUG\n#endif\n                       ..n];";
        const string expected = "        List<int> a = [\n                          ..\n                              ..n\n                      ];\n        List<int> d = [\n                          ..\n#if DEBUG\n#endif\n                              ..n\n                      ];";

        // Act & Assert
        AssertRuleResult(WrapInSpreadMethod(input), WrapInSpreadMethod(expected));
    }

    /// <summary>
    /// Wraps statements in a method of a class with the parameters and the helper the statements use
    /// </summary>
    /// <param name="statements">The statements, indented by eight spaces</param>
    /// <returns>The source text</returns>
    private static string WrapInMethod(string statements)
    {
        return $"using System;\n\nclass C\n{{\n    void M(int i, int[] arr, Range[] rs)\n    {{\n{statements}\n    }}\n\n    void Use(Range r)\n    {{\n    }}\n}}";
    }

    /// <summary>
    /// Wraps statements in a method of a class next to an extension that makes a range enumerable, so a range can be spread
    /// </summary>
    /// <param name="statements">The statements, indented by eight spaces</param>
    /// <returns>The source text</returns>
    private static string WrapInSpreadMethod(string statements)
    {
        return $"using System;\nusing System.Collections.Generic;\n\nstatic class RangeEnumeration\n{{\n    public static IEnumerator<int> GetEnumerator(this Range range)\n    {{\n        for (var i = range.Start.Value; i < range.End.Value; i++)\n        {{\n            yield return i;\n        }}\n    }}\n}}\n\nclass C\n{{\n    void M(int n)\n    {{\n{statements}\n    }}\n}}";
    }

    #endregion // Tests
}