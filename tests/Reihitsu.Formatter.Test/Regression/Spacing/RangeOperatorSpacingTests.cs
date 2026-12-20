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
    /// Wraps statements in a method of a class with the parameters and the helper the statements use
    /// </summary>
    /// <param name="statements">The statements, indented by eight spaces</param>
    /// <returns>The source text</returns>
    private static string WrapInMethod(string statements)
    {
        return $"using System;\n\nclass C\n{{\n    void M(int i, int[] arr, Range[] rs)\n    {{\n{statements}\n    }}\n\n    void Use(Range r)\n    {{\n    }}\n}}";
    }

    #endregion // Tests
}