using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.Spacing;

/// <summary>
/// Full-pipeline tests for the space behind the <c>..</c> of a spread element and of a slice pattern with a pattern: exactly one,
/// whatever follows, while a slice pattern without a pattern and a range operator stay tight
/// </summary>
[TestClass]
public class SpreadAndSliceSpacingTests : FormatterTestsBase
{
    #region Tests

    /// <summary>
    /// Verifies the specification example: a spread element and a slice pattern with a pattern get one space, while a slice pattern
    /// without a pattern and a range operator stay tight
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-044")]
    public void SpecExampleSpreadAndSliceHaveOneSpace()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int[] items, int[] arr)
                                 {
                                     int[] a = [.. items, ..arr, ..   arr, ..(items), ..new[] { 1 }];
                                     var b = arr is [1, ..var rest];
                                     var c = arr is [1, ..[2, ..]];
                                     var d = arr is [1, ..not null];
                                     var e = arr is [.., var last];
                                     var f = arr[..1];
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int[] items, int[] arr)
                                    {
                                        int[] a = [.. items, .. arr, .. arr, .. (items), .. new[] { 1 }];
                                        var b = arr is [1, .. var rest];
                                        var c = arr is [1, .. [2, ..]];
                                        var d = arr is [1, .. not null];
                                        var e = arr is [.., var last];
                                        var f = arr[..1];
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example of the spread of a range: one space, whether or not the range has a left operand, and the
    /// range itself stays tight
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-044")]
    [Requirement("FMT-SPACE-040")]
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
                                     List<int> a = [..1..n];
                                     List<int> b = [..^3..^1];
                                     List<int> c = [.. ..5];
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
                                        List<int> a = [.. 1..n];
                                        List<int> b = [.. ^3..^1];
                                        List<int> c = [.. ..5];
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a spread element's <c>..</c> gets one space in front of an expression that starts with a name or is a literal
    /// </summary>
    /// <param name="statement">The statement as written</param>
    /// <param name="formatted">The statement as formatted</param>
    [TestMethod]
    [Requirement("FMT-SPACE-044")]
    [DataRow("        Use([1, ..xs]);", "        Use([1, .. xs]);", DisplayName = "Identifier")]
    [DataRow("        Use([1, ..@class]);", "        Use([1, .. @class]);", DisplayName = "Verbatim identifier")]
    [DataRow("        Use([1, ..global::N.X]);", "        Use([1, .. global::N.X]);", DisplayName = "Alias qualifier")]
    [DataRow("        Use([1, ..$\"a\"]);", "        Use([1, .. $\"a\"]);", DisplayName = "Interpolated string")]
    [DataRow("        Use([1, ..\"a\"]);", "        Use([1, .. \"a\"]);", DisplayName = "String")]
    [DataRow("        Use([1, ..'c']);", "        Use([1, .. 'c']);", DisplayName = "Character")]
    [DataRow("        Use([1, ..  .5]);", "        Use([1, .. .5]);", DisplayName = "Literal that starts with a dot")]
    public void SpreadElementHasOneSpaceInFrontOfANameOrALiteral(string statement, string formatted)
    {
        AssertRuleResult(WrapInMethod(statement), WrapInMethod(formatted));
    }

    /// <summary>
    /// Verifies that a spread element's <c>..</c> gets one space in front of a prefix operator, which stays tight on its operand, and in front
    /// of a range
    /// </summary>
    /// <param name="statement">The statement as written</param>
    /// <param name="formatted">The statement as formatted</param>
    [TestMethod]
    [Requirement("FMT-SPACE-044")]
    [DataRow("        Use([1, ..-1]);", "        Use([1, .. -1]);", DisplayName = "Negative sign")]
    [DataRow("        Use([1, ..!a]);", "        Use([1, .. !a]);", DisplayName = "Prefix operator")]
    [DataRow("        Use([1, ..^1]);", "        Use([1, .. ^1]);", DisplayName = "Index operator")]
    [DataRow("        Use([1, ..&a]);", "        Use([1, .. &a]);", DisplayName = "Address-of operator")]
    [DataRow("        Use([1, ..1..n]);", "        Use([1, .. 1..n]);", DisplayName = "Range with a left operand")]
    [DataRow("        Use([1, ..  ..5]);", "        Use([1, .. ..5]);", DisplayName = "Range without a left operand")]
    public void SpreadElementHasOneSpaceInFrontOfAnOperator(string statement, string formatted)
    {
        AssertRuleResult(WrapInMethod(statement), WrapInMethod(formatted));
    }

    /// <summary>
    /// Verifies that a spread element's <c>..</c> gets one space in front of a parenthesis, a collection expression, a creation, and an
    /// <c>await</c>
    /// </summary>
    /// <param name="statement">The statement as written</param>
    /// <param name="formatted">The statement as formatted</param>
    [TestMethod]
    [Requirement("FMT-SPACE-044")]
    [DataRow("        Use([1, ..(xs)]);", "        Use([1, .. (xs)]);", DisplayName = "Parenthesis")]
    [DataRow("        Use([1, ..[1]]);", "        Use([1, .. [1]]);", DisplayName = "Collection expression")]
    [DataRow("        Use([1, ..new[] { 1 }]);", "        Use([1, .. new[] { 1 }]);", DisplayName = "Implicit array creation")]
    [DataRow("        Use([1, ..stackalloc[] { 1 }]);", "        Use([1, .. stackalloc [] { 1 }]);", DisplayName = "Stackalloc")]
    [DataRow("        Use([1, ..await t]);", "        Use([1, .. await t]);", DisplayName = "Await")]
    public void SpreadElementHasOneSpaceInFrontOfABracketOrAKeyword(string statement, string formatted)
    {
        AssertRuleResult(WrapInMethod(statement), WrapInMethod(formatted));
    }

    /// <summary>
    /// Verifies that a spread element's <c>..</c> gets one space wherever the element stands, also behind another spread element, and instead
    /// of several spaces or a tab
    /// </summary>
    /// <param name="statement">The statement as written</param>
    /// <param name="formatted">The statement as formatted</param>
    [TestMethod]
    [Requirement("FMT-SPACE-044")]
    [DataRow("        Use([.. xs, ..   xs, ..\txs, ..xs]);", "        Use([.. xs, .. xs, .. xs, .. xs]);", DisplayName = "Several spreads, spaces, and a tab")]
    [DataRow("        Use([with (1), ..xs]);", "        Use([with(1), .. xs]);", DisplayName = "Behind a with element")]
    [DataRow("        Use([..[..xs], 1]);", "        Use([.. [.. xs], 1]);", DisplayName = "Nested spread")]
    [DataRow("        List<int> a = [..xs];", "        List<int> a = [.. xs];", DisplayName = "Only element of a declaration")]
    [DataRow("        Use($\"[..xs] {Count([..xs]):..x}\");", "        Use($\"[..xs] {Count([.. xs]):..x}\");", DisplayName = "Interpolation hole next to text and a format text")]
    public void SpreadElementHasOneSpaceWhereverItStands(string statement, string formatted)
    {
        AssertRuleResult(WrapInMethod(statement), WrapInMethod(formatted));
    }

    /// <summary>
    /// Verifies that a slice pattern's <c>..</c> gets one space in front of a relational, combined, negated, or constant pattern
    /// </summary>
    /// <param name="statement">The statement as written</param>
    /// <param name="formatted">The statement as formatted</param>
    [TestMethod]
    [Requirement("FMT-SPACE-044")]
    [DataRow("        var a = o is [1, ..var x or 1];", "        var a = o is [1, .. var x or 1];", DisplayName = "Left operand of a combinator")]
    [DataRow("        var a = o is [1, ..> 3];", "        var a = o is [1, .. > 3];", DisplayName = "Relational pattern")]
    [DataRow("        var a = o is [1, ..>= 3 and < 5];", "        var a = o is [1, .. >= 3 and < 5];", DisplayName = "Relational patterns with a combinator")]
    [DataRow("        var a = o is [1, ..1];", "        var a = o is [1, .. 1];", DisplayName = "Constant")]
    [DataRow("        var a = o is [1, ..-1];", "        var a = o is [1, .. -1];", DisplayName = "Negative constant")]
    [DataRow("        var a = o is [1, ..not null];", "        var a = o is [1, .. not null];", DisplayName = "Negated pattern")]
    public void SlicePatternHasOneSpaceInFrontOfAnOperatorOrAConstant(string statement, string formatted)
    {
        AssertRuleResult(WrapInMethod(statement), WrapInMethod(formatted));
    }

    /// <summary>
    /// Verifies that a slice pattern's <c>..</c> gets one space in front of a designation, a discard, a type, and a pattern that starts with an
    /// opening bracket
    /// </summary>
    /// <param name="statement">The statement as written</param>
    /// <param name="formatted">The statement as formatted</param>
    [TestMethod]
    [Requirement("FMT-SPACE-044")]
    [DataRow("        var a = o is [1, ..var x];", "        var a = o is [1, .. var x];", DisplayName = "Designation")]
    [DataRow("        var a = o is [1, ..{ Length: 1 }];", "        var a = o is [1, .. { Length: 1 }];", DisplayName = "Property pattern")]
    [DataRow("        var a = o is [1, ..(> 1)];", "        var a = o is [1, .. (> 1)];", DisplayName = "Parenthesized pattern")]
    [DataRow("        var a = o is [1, ..[2, ..]];", "        var a = o is [1, .. [2, ..]];", DisplayName = "List pattern")]
    [DataRow("        var a = o is [1, .._];", "        var a = o is [1, .. _];", DisplayName = "Discard")]
    [DataRow("        var a = o is [1, ..int[] x];", "        var a = o is [1, .. int[] x];", DisplayName = "Array type")]
    public void SlicePatternHasOneSpaceInFrontOfADesignationOrABracket(string statement, string formatted)
    {
        AssertRuleResult(WrapInMethod(statement), WrapInMethod(formatted));
    }

    /// <summary>
    /// Verifies that a slice pattern's <c>..</c> gets one space as the first element behind several spaces, in a nested slice, and in an
    /// interpolation hole
    /// </summary>
    /// <param name="statement">The statement as written</param>
    /// <param name="formatted">The statement as formatted</param>
    [TestMethod]
    [Requirement("FMT-SPACE-044")]
    [DataRow("        var a = o is [..   var x, 1];", "        var a = o is [.. var x, 1];", DisplayName = "First element behind several spaces")]
    [DataRow("        var a = o is [1, ..[2, ..var x]];", "        var a = o is [1, .. [2, .. var x]];", DisplayName = "Nested slice")]
    [DataRow("        var a = $\"{(o is [..var x] ? 1 : 2)}\";", "        var a = $\"{(o is [.. var x] ? 1 : 2)}\";", DisplayName = "Interpolation hole")]
    public void SlicePatternHasOneSpaceWhereverItStands(string statement, string formatted)
    {
        AssertRuleResult(WrapInMethod(statement), WrapInMethod(formatted));
    }

    /// <summary>
    /// Verifies the other side: the <c>..</c> of a slice pattern without a pattern stays tight against the <c>,</c> or the
    /// <c>]</c> behind it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-044")]
    [Requirement("FMT-SPACE-004")]
    public void SliceWithoutAPatternStaysTight()
    {
        AssertRuleResult(WrapInMethod("        var a = o is [.. , 1];\n        var b = o is [1, .. ];\n        var c = o is [.. ];"),
                         WrapInMethod("        var a = o is [.., 1];\n        var b = o is [1, ..];\n        var c = o is [..];"));
    }

    /// <summary>
    /// Verifies that the later lines of an expression and of a pattern that span several lines follow their first token, which the
    /// space moves
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-044")]
    public void LaterLinesOfAWrappedElementFollowTheirFirstToken()
    {
        // Arrange
        const string input = """
                             using System.Linq;

                             class C
                             {
                                 void M(int[] xs)
                                 {
                                     int[] a = [
                                                   1,
                                                   ..xs.Where(x => x > 0)
                                                       .Select(x => x)
                                               ];
                                     var b = xs is [
                                                       1,
                                                       ..(
                                                             not null
                                                         )
                                                   ];
                                 }
                             }
                             """;
        const string expected = """
                                using System.Linq;

                                class C
                                {
                                    void M(int[] xs)
                                    {
                                        int[] a = [
                                                      1,
                                                      .. xs.Where(x => x > 0)
                                                           .Select(x => x)
                                                  ];
                                        var b = xs is [
                                                          1,
                                                          .. (
                                                                 not null
                                                             )
                                                      ];
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Wraps statements in a method of a class
    /// </summary>
    /// <param name="statements">The statements, indented by eight spaces</param>
    /// <returns>The source text</returns>
    private static string WrapInMethod(string statements)
    {
        return $"using System;\nusing System.Collections.Generic;\n\nunsafe class C\n{{\n    void M(int n, object o)\n    {{\n{statements}\n    }}\n}}";
    }

    #endregion // Methods
}