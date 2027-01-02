using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.LineBreaks;

/// <summary>
/// Full-pipeline tests for a wrap behind the <c>..</c> of a range inside a list element, which the line-break phase joins: two
/// <c>..</c> joined onto one line keep one space between them, because the parser composes the touching dots of <c>....</c> and rejects them,
/// while a comment or a directive in the gap is a shape the formatter refuses
/// </summary>
[TestClass]
public class RangeOperatorJoinTests : FormatterTestsBase
{
    #region Tests

    /// <summary>
    /// Verifies the reported input: a range whose right operand is a range without a left operand, and a range without operands
    /// inside a range without operands, both wrapped between the two <c>..</c> inside an element access, keep one space between
    /// the two <c>..</c> once joined
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-031")]
    public void WrapBetweenTwoRangeOperatorsIsJoinedWithASpace()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int[] a)
                                 {
                                     var q = a[1 ..
                                         ..2];
                                     var r = a[..
                                         ..];
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int[] a)
                                    {
                                        var q = a[1.. ..2];
                                        var r = a[.. ..];
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the parents and operand cells of the join between two <c>..</c>: a range with a left operand and an inner range
    /// without operands, a conditional element access, and an argument of an invocation
    /// </summary>
    /// <param name="statement">The statement as written</param>
    /// <param name="formatted">The statement as formatted</param>
    [TestMethod]
    [Requirement("FMT-BREAK-031")]
    [DataRow("        var d = a[1 ..\n            ..];", "        var d = a[1.. ..];", DisplayName = "Inner range without operands in an element access")]
    [DataRow("        var e = a?[1 ..\n            ..2];", "        var e = a?[1.. ..2];", DisplayName = "Conditional element access")]
    [DataRow("        N(1 ..\n            ..2);", "        N(1.. ..2);", DisplayName = "Argument of an invocation")]
    public void WrapBetweenTwoRangeOperatorsIsJoinedWithASpaceInEachParent(string statement, string formatted)
    {
        AssertRuleResult(WrapInMethod(statement), WrapInMethod(formatted));
    }

    /// <summary>
    /// Verifies the neighbour of the two <c>..</c>: a range in front of a real literal written without its integer part, wrapped
    /// behind its <c>..</c>, keeps one space in front of the literal once joined
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-031")]
    public void WrapBetweenRangeOperatorAndRealLiteralWithoutIntegerPartIsJoinedWithASpace()
    {
        AssertRuleResult(WrapInMethod("        var f = a[1 ..\n            .5];"), WrapInMethod("        var f = a[1.. .5];"));
    }

    /// <summary>
    /// Verifies that a block comment behind the first <c>..</c>, in front of the second, is a shape the formatter refuses
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    public void BlockCommentBetweenTwoRangeOperatorsIsUnsupported()
    {
        AssertUnsupportedFor(RangeOperatorCommentReason, WrapInMethod("        var p = a[1 .. /* c */\n            ..2];"), "/* c */");
    }

    /// <summary>
    /// Verifies that an end-of-line comment behind the first <c>..</c>, in front of the second, is a shape the formatter refuses
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    public void EndOfLineCommentBetweenTwoRangeOperatorsIsUnsupported()
    {
        AssertUnsupportedFor(RangeOperatorCommentReason, WrapInMethod("        var q = a[1 .. // c\n            ..2];"), "// c");
    }

    /// <summary>
    /// Verifies that a directive between the two <c>..</c> is a shape the formatter refuses
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    public void DirectiveBetweenTwoRangeOperatorsIsUnsupported()
    {
        AssertUnsupportedFor(RangeOperatorCommentReason, WrapInMethod("        var r = a[1 ..\n#if DEBUG\n#endif\n            ..2];"), "#if DEBUG");
    }

    /// <summary>
    /// Wraps statements in a method of a class with the array and the invoked method the statements use
    /// </summary>
    /// <param name="statements">The statements, indented by eight spaces</param>
    /// <returns>The source text</returns>
    private static string WrapInMethod(string statements)
    {
        return $"using System;\n\nclass C\n{{\n    void M(int[] a)\n    {{\n{statements}\n    }}\n\n    void N(Range r)\n    {{\n    }}\n}}";
    }

    #endregion // Tests
}