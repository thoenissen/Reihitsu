using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.Spacing;

/// <summary>
/// Full-pipeline tests for the whitespace on both sides of the <c>..</c> of a range expression: none, whichever operands are
/// written and wherever the range stands, while the <c>..</c> of a spread element and of a slice pattern with a
/// pattern gets one space
/// </summary>
[TestClass]
public class RangeOperatorSpacingTests : FormatterTestsBase
{
    #region Tests

    /// <summary>
    /// Verifies the specification example: a range loses the whitespace on both sides of its <c>..</c>, whichever operands it has,
    /// while a spread element and a slice pattern have one space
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
    /// collection expression next to spread elements, which have one space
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
    [DataRow("        Range[] f = [i .. 2, .. rs, ..rs];", "        Range[] f = [i..2, .. rs, .. rs];", DisplayName = "Collection element next to spreads")]
    [DataRow("        var g = arr[(i .. 2).End];", "        var g = arr[(i..2).End];", DisplayName = "Parenthesized range")]
    public void RangeOperatorLosesTheWhitespaceOnBothSides(string statement, string tight)
    {
        AssertRuleResult(WrapInMethod(statement), WrapInMethod(tight));
    }

    /// <summary>
    /// Verifies the other side of the rule: the <c>..</c> of a slice pattern and of a spread element is no range operator — it is
    /// not tightened and gets one space — and a slice pattern without a subpattern stays tight
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-040")]
    [Requirement("FMT-SPACE-044")]
    public void SpreadAndSlicePatternHaveOneSpace()
    {
        AssertRuleResult(WrapInMethod("        var a = arr is [.., 1];\n        var b = arr is [1, ..var rest];\n        int[] c = [..arr, .. arr];"),
                         WrapInMethod("        var a = arr is [.., 1];\n        var b = arr is [1, .. var rest];\n        int[] c = [.. arr, .. arr];"));
    }

    /// <summary>
    /// Verifies that a comment or a directive next to a range's <c>..</c> — in front of it, behind it, and between it and a
    /// neighbouring dot — is a shape the formatter refuses
    /// </summary>
    /// <param name="statement">The statement that holds the comment or the directive</param>
    /// <param name="shapeText">The text of the reported comment or directive</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [DataRow("        var a = arr[1 /* c */ .. 2];", "/* c */", DisplayName = "Comment the left operand carries")]
    [DataRow("        var b = arr[1.. /* d */ 2];", "/* d */", DisplayName = "Comment the .. carries")]
    [DataRow("        var c = arr[i .. /* c */ .5];", "/* c */", DisplayName = "Comment between the .. and a literal that starts with a dot")]
    [DataRow("        var d = arr[i ..\n#if DEBUG\n#endif\n            .5];", "#if DEBUG", DisplayName = "Directive between the .. and a literal that starts with a dot")]
    public void CommentOrDirectiveNextToTheRangeOperatorIsUnsupported(string statement, string shapeText)
    {
        AssertUnsupportedFor(RangeOperatorCommentReason, WrapInMethod(statement), shapeText);
    }

    /// <summary>
    /// Verifies the second specification example: a spread element whose operand is a range has one space, while
    /// the range's own gap behind its <c>..</c> and around a <c>..</c> between two operands is removed
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-040")]
    [Requirement("FMT-SPACE-044")]
    public void SpecExampleSpreadOfARangeHasOneSpace()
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
    /// the range's <c>..</c> is the spread's <c>..</c>, the gap is one space; when it is the range's left operand, the gap is
    /// removed, and the spread has one space in front of that operand. The range's own gap behind its <c>..</c> is removed in both cases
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
    [DataRow("        List<int> g = [..1 .. n];", "        List<int> g = [.. 1..n];", DisplayName = "Spread written tight in front of a left operand")]
    [DataRow("        List<int> h = [.. 1 ..];", "        List<int> h = [.. 1..];", DisplayName = "Range without a right operand")]
    [Requirement("FMT-SPACE-044")]
    public void SpreadInFrontOfARangeHasOneSpace(string statement, string formatted)
    {
        AssertRuleResult(WrapInSpreadMethod(statement), WrapInSpreadMethod(formatted));
    }

    /// <summary>
    /// Verifies that a comment or a directive between a spread's <c>..</c> and a range's <c>..</c> is a shape the formatter refuses
    /// </summary>
    /// <param name="statement">The statement that holds the comment or the directive</param>
    /// <param name="shapeText">The text of the reported comment or directive</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [DataRow("        List<int> a = [.. /* c */ ..n];", "/* c */", DisplayName = "Comment")]
    [DataRow("        List<int> d = [..\n#if DEBUG\n#endif\n                       ..n];", "#if DEBUG", DisplayName = "Directive")]
    public void CommentOrDirectiveBetweenASpreadAndARangeIsUnsupported(string statement, string shapeText)
    {
        AssertUnsupportedFor(SpreadOrSliceCommentReason, WrapInSpreadMethod(statement), shapeText);
    }

    /// <summary>
    /// Verifies that a line break between a spread's <c>..</c> and a range's <c>..</c> is joined with one space between the two
    /// <c>..</c> tokens, while the list keeps its element on a line of its own
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-072")]
    public void LineBreakBetweenASpreadAndARangeIsJoinedWithASpace()
    {
        // Arrange
        const string input = "        List<int> a = [..\n..n];";
        const string expected = "        List<int> a = [\n                          .. ..n\n                      ];";

        // Act & Assert
        AssertRuleResult(WrapInSpreadMethod(input), WrapInSpreadMethod(expected));
    }

    /// <summary>
    /// Verifies the third specification example: a gap between a range's <c>..</c> and a neighbouring dot — another range's
    /// <c>..</c> or a real literal written without its integer part — keeps the author's spacing, while the range's gap on the
    /// other side is removed
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-040")]
    public void SpecExampleGapNextToADotIsKept()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int[] a)
                                 {
                                     var p = a[.. ..];
                                     var q = a[1 .. ..2];
                                     var r = a[.. .. 2];
                                     var t = a[1 .. .5];
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int[] a)
                                    {
                                        var p = a[.. ..];
                                        var q = a[1.. ..2];
                                        var r = a[.. ..2];
                                        var t = a[1.. .5];
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the cells of the dot boundary between the <c>..</c> of two ranges: an outer range's <c>..</c> in front of an inner range's
    /// <c>..</c> keeps one space, and a run of spaces in such a gap collapses to it. The range's gap on the other side is removed in every cell
    /// </summary>
    /// <param name="statement">The statement as written</param>
    /// <param name="formatted">The statement as formatted</param>
    [TestMethod]
    [Requirement("FMT-SPACE-040")]
    [DataRow("        var a = arr[.. ..];", "        var a = arr[.. ..];", DisplayName = "Range without operands behind a range without operands")]
    [DataRow("        var b = arr[i .. ..2];", "        var b = arr[i.. ..2];", DisplayName = "Inner range behind the left operand's range")]
    [DataRow("        var c = arr[.. .. i];", "        var c = arr[.. ..i];", DisplayName = "Outer range in front of an inner range with a right operand")]
    [DataRow("        var d = arr[i .. ..];", "        var d = arr[i.. ..];", DisplayName = "Inner range without operands")]
    [DataRow("        var e = arr[i ..   ..2];", "        var e = arr[i.. ..2];", DisplayName = "Run of spaces between two ranges collapses")]
    public void GapBetweenTwoRangesKeepsOneSpace(string statement, string formatted)
    {
        AssertRuleResult(WrapInMethod(statement), WrapInMethod(formatted));
    }

    /// <summary>
    /// Verifies the cells of the dot boundary between a range's <c>..</c> and a real literal without its integer part, with each suffix: the
    /// gap keeps one space, and a tab in such a gap collapses to it. The range's gap on the other side is removed in every cell
    /// </summary>
    /// <param name="statement">The statement as written</param>
    /// <param name="formatted">The statement as formatted</param>
    [TestMethod]
    [Requirement("FMT-SPACE-040")]
    [DataRow("        var f = arr[i .. .5];", "        var f = arr[i.. .5];", DisplayName = "Real literal without integer part")]
    [DataRow("        var g = arr[i .. .5f];", "        var g = arr[i.. .5f];", DisplayName = "Float literal without integer part")]
    [DataRow("        var h = arr[i .. .5m];", "        var h = arr[i.. .5m];", DisplayName = "Decimal literal without integer part")]
    [DataRow("        var k = arr[i .. .5e1];", "        var k = arr[i.. .5e1];", DisplayName = "Literal with exponent without integer part")]
    [DataRow("        var l = arr[..\t.5];", "        var l = arr[.. .5];", DisplayName = "Tab in front of a literal collapses")]
    [DataRow("        var m = arr[^1 .. .5];", "        var m = arr[^1.. .5];", DisplayName = "Index left operand in front of a literal")]
    public void GapBetweenARangeAndALiteralThatStartsWithADotKeepsOneSpace(string statement, string formatted)
    {
        AssertRuleResult(WrapInMethod(statement), WrapInMethod(formatted));
    }

    /// <summary>
    /// Verifies the other side of the dot boundary: a neighbour that holds a dot but does not touch the range's <c>..</c> with it —
    /// a real literal with its integer part on either side, a member access in front, a member access behind — loses the gap
    /// </summary>
    /// <param name="statement">The statement as written</param>
    /// <param name="tight">The statement without the whitespace around the range operator</param>
    [TestMethod]
    [Requirement("FMT-SPACE-040")]
    [DataRow("        var a = arr[i .. 0.5];", "        var a = arr[i..0.5];", DisplayName = "Real literal with integer part behind")]
    [DataRow("        var b = arr[5.0 .. i];", "        var b = arr[5.0..i];", DisplayName = "Real literal with integer part in front")]
    [DataRow("        var c = arr[rs.Length .. i];", "        var c = arr[rs.Length..i];", DisplayName = "Member access in front")]
    [DataRow("        var d = arr[i .. rs.Length];", "        var d = arr[i..rs.Length];", DisplayName = "Member access behind")]
    public void DotInsideANeighbourDoesNotKeepTheGap(string statement, string tight)
    {
        AssertRuleResult(WrapInMethod(statement), WrapInMethod(tight));
    }

    /// <summary>
    /// Verifies a line break between a range's <c>..</c> and a literal that starts with a dot: a plain line break that the
    /// line-break phase joins keeps the separator the join wrote, so the two dots are not glued
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-040")]
    [Requirement("FMT-SPACE-002")]
    public void LineBreakBetweenARangeAndADotDoesNotGlueTheDots()
    {
        // Arrange
        const string input = "        var a = arr[i ..\n            .5];";
        const string expected = "        var a = arr[i.. .5];";

        // Act & Assert
        AssertRuleResult(WrapInMethod(input), WrapInMethod(expected));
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