using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.LineBreaks;

/// <summary>
/// Full-pipeline tests for the join of a relational pattern's value onto its operator (FMT-BREAK-049): the value joins
/// <c>&lt;</c>, <c>&lt;=</c>, <c>&gt;</c>, or <c>&gt;=</c> wherever the pattern stands, while the operator of a relational
/// expression is laid out as a binary operator
/// </summary>
[TestClass]
public class RelationalPatternJoinTests : FormatterTestsBase
{
    #region Methods

    /// <summary>
    /// Verifies the specification example: the value joins its operator behind <c>is</c>, behind a combinator, across a blank
    /// line, and in a switch-expression arm
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-049")]
    public void SpecExampleValueJoinsItsOperator()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int M(object o, int i)
                                 {
                                     var k = o is >
                                         1;
                                     var m = o is <=
                                         1 or >=

                                         9;

                                     return i switch
                                     {
                                         <
                                             0 => -1,
                                         _ => 0,
                                     };
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int M(object o, int i)
                                    {
                                        var k = o is > 1;
                                        var m = o is <= 1 or >= 9;

                                        return i switch
                                               {
                                                   < 0 => -1,
                                                   _ => 0,
                                               };
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies each operator and each place a relational pattern stands: the value joins its operator
    /// </summary>
    /// <param name="statement">The statement with the line break behind the operator</param>
    /// <param name="joined">The joined statement</param>
    [TestMethod]
    [Requirement("FMT-BREAK-049")]
    [DataRow("        var k = o is <\n            1;", "        var k = o is < 1;", DisplayName = "Less than")]
    [DataRow("        var k = o is <=\n            1;", "        var k = o is <= 1;", DisplayName = "Less than or equal")]
    [DataRow("        var k = o is >\n            1;", "        var k = o is > 1;", DisplayName = "Greater than")]
    [DataRow("        var k = o is >=\n            1;", "        var k = o is >= 1;", DisplayName = "Greater than or equal")]
    [DataRow("        var k = o is not >\n            1;", "        var k = o is not > 1;", DisplayName = "Behind not")]
    [DataRow("        var k = o is > 0 and <\n            9;", "        var k = o is > 0 and < 9;", DisplayName = "Behind and")]
    [DataRow("        var k = o is >\n\n            1;", "        var k = o is > 1;", DisplayName = "Across a blank line")]
    [DataRow("        Use(o is >\n            1);", "        Use(o is > 1);", DisplayName = "Inside a list element")]
    public void ValueJoinsItsOperatorWhereverThePatternStands(string statement, string joined)
    {
        AssertRuleResult(WrapInMethod(statement), WrapInMethod(joined));
    }

    /// <summary>
    /// Verifies a relational pattern inside a property, a positional, and a list pattern: the value joins its operator. The
    /// test asserts the join alone, because the layout of the enclosing pattern, written over several lines, belongs to other
    /// requirements
    /// </summary>
    /// <param name="statement">The statement with the line break behind the operator</param>
    /// <param name="joined">The joined operator and value, as the output must hold them</param>
    [TestMethod]
    [Requirement("FMT-BREAK-049")]
    [DataRow("        var k = s is { Length: >\n            0 };", "Length: > 0", DisplayName = "Property pattern")]
    [DataRow("        var k = o is (>\n            0, _);", "> 0,", DisplayName = "Positional pattern")]
    [DataRow("        var k = a is [>\n            1, ..];", "> 1,", DisplayName = "List pattern")]
    public void ValueJoinsItsOperatorInsideAnEnclosingPattern(string statement, string joined)
    {
        var input = WrapInMethod(statement);

        foreach (var endOfLine in _lineEndings)
        {
            var output = FormatterPass.Format(NormalizeLineEndings(input, endOfLine), endOfLine, null);

            Assert.Contains(joined,
                            output,
                            $"The value must join its operator under {DescribeLineEnding(endOfLine)} line endings:{endOfLine}{output}");
        }

        AssertSupported(input);
    }

    /// <summary>
    /// Verifies a relational pattern a <c>case</c> label introduces: the value joins its operator
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-049")]
    public void ValueOfARelationalPatternInACaseLabelJoinsItsOperator()
    {
        // Arrange
        var input = WrapInMethod("        switch (x)\n        {\n            case >\n                1:\n                break;\n        }");
        var expected = WrapInMethod("        switch (x)\n        {\n            case > 1:\n                break;\n        }");

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the other side: the operator of a relational expression is a binary operator, which moves to the start of the
    /// next line with its right operand (FMT-BREAK-017), not the operator of a pattern
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-049")]
    public void OperatorOfARelationalExpressionIsLaidOutAsABinaryOperator()
    {
        // Arrange
        var input = WrapInMethod("        var r = x >\n            1;");
        var expected = WrapInMethod("        var r = x\n                > 1;");

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Wraps statements in a method of a class, with the parameters and helpers the statements use
    /// </summary>
    /// <param name="statements">The statements, indented by eight spaces</param>
    /// <returns>The source text</returns>
    private static string WrapInMethod(string statements)
    {
        return $"class C\n{{\n    void M(object o, string s, int[] a, int x)\n    {{\n{statements}\n    }}\n\n    void Use(object value)\n    {{\n    }}\n}}";
    }

    #endregion // Methods
}