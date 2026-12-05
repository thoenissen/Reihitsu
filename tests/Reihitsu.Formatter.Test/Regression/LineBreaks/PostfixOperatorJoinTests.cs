using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.LineBreaks;

/// <summary>
/// Full-pipeline tests for the join of a postfix <c>++</c> or <c>--</c> onto its operand's line (FMT-BREAK-053): the operator
/// joins wherever the expression stands, and a construct around it that is laid out by whether it spans several lines is judged
/// as the line it becomes
/// </summary>
[TestClass]
public class PostfixOperatorJoinTests : FormatterTestsBase
{
    #region Methods

    /// <summary>
    /// Verifies the specification example: the operator joins its operand in a statement, an argument list becomes the one-line
    /// list it becomes, and a collection expression written over several lines keeps one element per line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-053")]
    public void SpecExampleOperatorJoinsItsOperand()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int i)
                                 {
                                     i
                                         ++;
                                     Baz(i
                                         --, 2);
                                     int[] e = [i
                                         ++, 2];
                                 }

                                 void Baz(int a, int b)
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int i)
                                    {
                                        i++;
                                        Baz(i--, 2);

                                        int[] e = [
                                                      i++,
                                                      2
                                                  ];
                                    }

                                    void Baz(int a, int b)
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the places a postfix expression stands: the operator joins its operand's line
    /// </summary>
    /// <param name="statement">The statement with the line break in front of the operator</param>
    /// <param name="joined">The joined statement</param>
    [TestMethod]
    [Requirement("FMT-BREAK-053")]
    [DataRow("        x\n            ++;", "        x++;", DisplayName = "Increment statement")]
    [DataRow("        x\n            --;", "        x--;", DisplayName = "Decrement statement")]
    [DataRow("        x\n\n            ++;", "        x++;", DisplayName = "Across a blank line")]
    [DataRow("        Use(x\n            ++, 2);", "        Use(x++, 2);", DisplayName = "Argument")]
    [DataRow("        a[0]\n            ++;", "        a[0]++;", DisplayName = "Element access operand")]
    [DataRow("        var h = $\"{x\n            ++}\";", "        var h = $\"{x++}\";", DisplayName = "Interpolation hole")]
    [DataRow("        Func<int> f = () => x\n            ++;", "        Func<int> f = () => x++;", DisplayName = "Lambda body")]
    [DataRow("        var v = b ? x\n            ++ : 0;", "        var v = b ? x++ : 0;", DisplayName = "Branch of a conditional expression")]
    [DataRow("        var v = x\n            ++ + ++\n            x;", "        var v = x++ + ++x;", DisplayName = "Next to a prefix increment")]
    public void OperatorJoinsItsOperandWhereverTheExpressionStands(string statement, string joined)
    {
        AssertRuleResult(WrapInMethod(statement), WrapInMethod(joined));
    }

    /// <summary>
    /// Verifies the incrementor of a <c>for</c> header: the operator joins its operand, and the header becomes one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-053")]
    public void OperatorInTheIncrementorOfAForHeaderJoinsItsOperand()
    {
        // Arrange
        var input = WrapInMethod("        for (var i = 0; i < 3; i\n            ++)\n        {\n        }");
        var expected = WrapInMethod("        for (var i = 0; i < 3; i++)\n        {\n        }");

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Wraps statements in a method of a class, with the parameters and helper the statements use
    /// </summary>
    /// <param name="statements">The statements, indented by eight spaces</param>
    /// <returns>The source text</returns>
    private static string WrapInMethod(string statements)
    {
        return $"using System;\n\nclass C\n{{\n    void M(int x, int[] a, bool b)\n    {{\n{statements}\n    }}\n\n    void Use(int value, int other)\n    {{\n    }}\n}}";
    }

    #endregion // Methods
}