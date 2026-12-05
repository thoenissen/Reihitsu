using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.LineBreaks;

/// <summary>
/// Full-pipeline tests for the join of a prefix operator's operand onto the operator (FMT-BREAK-050): the operand joins every
/// prefix unary operator wherever the expression stands, with one space where the two tokens would otherwise read as one, while
/// a binary operator spelled with the same token is laid out as a binary operator
/// </summary>
[TestClass]
public class PrefixOperatorJoinTests : FormatterTestsBase
{
    #region Methods

    /// <summary>
    /// Verifies the specification example: each operand joins its operator, <c>-⏎-a</c> becomes <c>- -a</c>, and the blank lines
    /// around the expression statement <c>++a;</c> are those of a statement written on one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-050")]
    public void SpecExampleOperandJoinsItsOperator()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int a, bool b, int[] r)
                                 {
                                     var n = -
                                         a;
                                     var t = !
                                         b;
                                     var u = ~
                                         a;
                                     var v = -
                                         -a;
                                     ++
                                         a;
                                     var w = r[^
                                         1];
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int a, bool b, int[] r)
                                    {
                                        var n = -a;
                                        var t = !b;
                                        var u = ~a;
                                        var v = - -a;

                                        ++a;

                                        var w = r[^1];
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification sentence on an unsafe context: the address-of <c>&amp;</c> and the indirection <c>*</c> join
    /// their operand alike
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-050")]
    public void AddressOfAndIndirectionJoinTheirOperand()
    {
        // Arrange
        var input = WrapInUnsafeMethod("        int* q = &\n            a;\n        var v = *\n            q;");
        var expected = WrapInUnsafeMethod("        int* q = &a;\n        var v = *q;");

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies each prefix operator: the operand joins the operator
    /// </summary>
    /// <param name="statement">The statement with the line break behind the operator</param>
    /// <param name="joined">The joined statement</param>
    [TestMethod]
    [Requirement("FMT-BREAK-050")]
    [DataRow("        var v = +\n            x;", "        var v = +x;", DisplayName = "Unary plus")]
    [DataRow("        var v = -\n            x;", "        var v = -x;", DisplayName = "Unary minus")]
    [DataRow("        var v = !\n            b;", "        var v = !b;", DisplayName = "Logical negation")]
    [DataRow("        var v = ~\n            x;", "        var v = ~x;", DisplayName = "Bitwise complement")]
    [DataRow("        ++\n            x;", "        ++x;", DisplayName = "Prefix increment")]
    [DataRow("        --\n            x;", "        --x;", DisplayName = "Prefix decrement")]
    [DataRow("        Index i = ^\n            1;", "        Index i = ^1;", DisplayName = "Index from end")]
    [DataRow("        var v = -\n\n            x;", "        var v = -x;", DisplayName = "Across a blank line")]
    public void EachPrefixOperatorJoinsItsOperand(string statement, string joined)
    {
        AssertRuleResult(WrapInMethod(statement), WrapInMethod(joined));
    }

    /// <summary>
    /// Verifies the minimal separator: where the operator and the operand's first token written without whitespace would read as
    /// one token, the join writes one space, and nowhere else
    /// </summary>
    /// <param name="statement">The statement with the line break behind the operator</param>
    /// <param name="joined">The joined statement</param>
    [TestMethod]
    [Requirement("FMT-BREAK-050")]
    [DataRow("        var v = -\n            -x;", "        var v = - -x;", DisplayName = "Minus in front of minus")]
    [DataRow("        var v = +\n            +x;", "        var v = + +x;", DisplayName = "Plus in front of plus")]
    [DataRow("        var v = -\n            --x;", "        var v = - --x;", DisplayName = "Minus in front of a prefix decrement")]
    [DataRow("        var v = +\n            ++x;", "        var v = + ++x;", DisplayName = "Plus in front of a prefix increment")]
    [DataRow("        var v = !\n            !b;", "        var v = !!b;", DisplayName = "Negation in front of a negation")]
    [DataRow("        var v = -\n            -\n            x;", "        var v = - -x;", DisplayName = "Two nested joins")]
    public void JoinWritesTheMinimalSeparator(string statement, string joined)
    {
        AssertRuleResult(WrapInMethod(statement), WrapInMethod(joined));
    }

    /// <summary>
    /// Verifies the places a prefix expression stands: the operand joins its operator in a return statement, an argument, a
    /// lambda's body, an interpolation hole, a switch arm, and a pattern's constant
    /// </summary>
    /// <param name="statement">The statement with the line break behind the operator</param>
    /// <param name="joined">The joined statement</param>
    [TestMethod]
    [Requirement("FMT-BREAK-050")]
    [DataRow("        Use(-\n            x);", "        Use(-x);", DisplayName = "Argument")]
    [DataRow("        Func<int> f = () => -\n            x;", "        Func<int> f = () => -x;", DisplayName = "Lambda body")]
    [DataRow("        var h = $\"{-\n            x}\";", "        var h = $\"{-x}\";", DisplayName = "Interpolation hole")]
    [DataRow("        var w = x switch\n                {\n                    1 => -\n                        x,\n                    _ => 0,\n                };", "        var w = x switch\n                {\n                    1 => -x,\n                    _ => 0,\n                };", DisplayName = "Switch arm")]
    [DataRow("        var p = o is -\n            1;", "        var p = o is -1;", DisplayName = "Constant of a pattern")]
    [DataRow("        if (!\n            b)\n        {\n        }", "        if (!b)\n        {\n        }", DisplayName = "Condition of an if statement")]
    public void OperandJoinsItsOperatorWhereverTheExpressionStands(string statement, string joined)
    {
        AssertRuleResult(WrapInMethod(statement), WrapInMethod(joined));
    }

    /// <summary>
    /// Verifies a prefix expression whose operator stands behind <c>return</c>: the operand joins its operator
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-050")]
    public void OperandOfAReturnedPrefixExpressionJoinsItsOperator()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int M(int x)
                                 {
                                     return -
                                         x;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int M(int x)
                                    {
                                        return -x;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the other side: the <c>-</c> of a subtraction is a binary operator, which moves to the start of the next line
    /// with its right operand (FMT-BREAK-017), not a prefix operator
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-050")]
    public void BinaryOperatorSpelledLikeAPrefixOperatorIsLaidOutAsABinaryOperator()
    {
        // Arrange
        var input = WrapInMethod("        var d = x -\n            x;");
        var expected = WrapInMethod("        var d = x\n                - x;");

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
        return $"using System;\n\nclass C\n{{\n    void M(int x, bool b, object o)\n    {{\n{statements}\n    }}\n\n    void Use(object value)\n    {{\n    }}\n}}";
    }

    /// <summary>
    /// Wraps statements in an unsafe method of a class, with the parameter the statements use
    /// </summary>
    /// <param name="statements">The statements, indented by eight spaces</param>
    /// <returns>The source text</returns>
    private static string WrapInUnsafeMethod(string statements)
    {
        return $"class C\n{{\n    unsafe void M(int a)\n    {{\n{statements}\n    }}\n}}";
    }

    #endregion // Methods
}