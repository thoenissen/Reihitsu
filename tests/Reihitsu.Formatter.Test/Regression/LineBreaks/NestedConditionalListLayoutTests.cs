using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.LineBreaks;

/// <summary>
/// Full-pipeline tests for a list whose element is a conditional with a nested conditional in a branch, bare or in
/// parentheses, written on one line: the line-break phase spreads the conditional, and the list counts those line breaks,
/// so it gets one element per line on the first pass
/// </summary>
[TestClass]
public class NestedConditionalListLayoutTests : FormatterTestsBase
{
    #region Methods

    /// <summary>
    /// Verifies that an argument list whose first argument is a conditional with a bare nested conditional, written on one
    /// line, gets one argument per line on the first pass
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-013")]
    [Requirement("FMT-PIPE-004")]
    public void ArgumentListHoldingABareNestedConditionalGetsOneArgumentPerLineInOnePass()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int N(int i, int j)
                                 {
                                     return i + j;
                                 }

                                 void M(bool a, bool b, int x)
                                 {
                                     var n = N(a ? b ? 1 : 2 : 3, 4);
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int N(int i, int j)
                                    {
                                        return i + j;
                                    }

                                    void M(bool a, bool b, int x)
                                    {
                                        var n = N(a
                                                      ? b
                                                          ? 1
                                                          : 2
                                                      : 3,
                                                  4);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an argument list whose first argument is a conditional with a nested conditional in parentheses, written
    /// on one line, gets one argument per line on the first pass
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-013")]
    [Requirement("FMT-PIPE-004")]
    public void ArgumentListHoldingAParenthesizedNestedConditionalGetsOneArgumentPerLineInOnePass()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int N(int i, int j)
                                 {
                                     return i + j;
                                 }

                                 void M(bool a, bool b, int x)
                                 {
                                     var n = N(a ? (b ? 1 : 2) : 3, 4);
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int N(int i, int j)
                                    {
                                        return i + j;
                                    }

                                    void M(bool a, bool b, int x)
                                    {
                                        var n = N(a
                                                      ? (b
                                                             ? 1
                                                             : 2)
                                                      : 3,
                                                  4);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an argument list whose first argument holds, inside a parenthesized operand, a conditional with a bare
    /// nested conditional, written on one line, gets one argument per line on the first pass
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-013")]
    [Requirement("FMT-PIPE-004")]
    public void ArgumentListWhoseArgumentHoldsABareNestedConditionalDeeperGetsOneArgumentPerLineInOnePass()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int N(int i, int j)
                                 {
                                     return i + j;
                                 }

                                 void M(bool a, bool b, int x)
                                 {
                                     var d = N(x + (a ? b ? 1 : 2 : 3), 4);
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int N(int i, int j)
                                    {
                                        return i + j;
                                    }

                                    void M(bool a, bool b, int x)
                                    {
                                        var d = N(x + (a
                                                           ? b
                                                               ? 1
                                                               : 2
                                                           : 3),
                                                  4);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an argument list whose first argument holds, inside a parenthesized operand, a conditional with a nested
    /// conditional in parentheses, written on one line, gets one argument per line on the first pass
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-013")]
    [Requirement("FMT-PIPE-004")]
    public void ArgumentListWhoseArgumentHoldsAParenthesizedNestedConditionalDeeperGetsOneArgumentPerLineInOnePass()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int N(int i, int j)
                                 {
                                     return i + j;
                                 }

                                 void M(bool a, bool b, int x)
                                 {
                                     var d = N(x + (a ? (b ? 1 : 2) : 3), 4);
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int N(int i, int j)
                                    {
                                        return i + j;
                                    }

                                    void M(bool a, bool b, int x)
                                    {
                                        var d = N(x + (a
                                                           ? (b
                                                                  ? 1
                                                                  : 2)
                                                           : 3),
                                                  4);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an attribute argument list whose first argument is a conditional with a bare nested conditional, written
    /// on one line, gets one argument per line on the first pass
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-013")]
    [Requirement("FMT-PIPE-004")]
    public void AttributeArgumentListHoldingABareNestedConditionalGetsOneArgumentPerLineInOnePass()
    {
        // Arrange
        const string input = """
                             using System;

                             [AttributeUsage(AttributeTargets.All)]
                             class AAttribute : Attribute
                             {
                                 public AAttribute(int x, int y)
                                 {
                                 }
                             }

                             class C
                             {
                                 const bool T = true;
                                 const bool F = false;

                                 [A(T ? F ? 1 : 2 : 3, 4)]
                                 void M()
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                [AttributeUsage(AttributeTargets.All)]
                                class AAttribute : Attribute
                                {
                                    public AAttribute(int x, int y)
                                    {
                                    }
                                }

                                class C
                                {
                                    const bool T = true;
                                    const bool F = false;

                                    [A(T
                                           ? F
                                               ? 1
                                               : 2
                                           : 3,
                                       4)]
                                    void M()
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an attribute argument list whose first argument is a conditional with a nested conditional in parentheses,
    /// written on one line, gets one argument per line on the first pass
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-013")]
    [Requirement("FMT-PIPE-004")]
    public void AttributeArgumentListHoldingAParenthesizedNestedConditionalGetsOneArgumentPerLineInOnePass()
    {
        // Arrange
        const string input = """
                             using System;

                             [AttributeUsage(AttributeTargets.All)]
                             class AAttribute : Attribute
                             {
                                 public AAttribute(int x, int y)
                                 {
                                 }
                             }

                             class C
                             {
                                 const bool T = true;
                                 const bool F = false;

                                 [A(T ? (F ? 1 : 2) : 3, 4)]
                                 void M()
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                [AttributeUsage(AttributeTargets.All)]
                                class AAttribute : Attribute
                                {
                                    public AAttribute(int x, int y)
                                    {
                                    }
                                }

                                class C
                                {
                                    const bool T = true;
                                    const bool F = false;

                                    [A(T
                                           ? (F
                                                  ? 1
                                                  : 2)
                                           : 3,
                                       4)]
                                    void M()
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a parameter list whose first parameter has a conditional with a bare nested conditional as its default
    /// value, written on one line, gets one parameter per line on the first pass
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-013")]
    [Requirement("FMT-PIPE-004")]
    public void ParameterListWithABareNestedConditionalDefaultValueGetsOneParameterPerLineInOnePass()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 const bool T = true;
                                 const bool F = false;

                                 void M(int p = T ? F ? 1 : 2 : 3, int q = 0)
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    const bool T = true;
                                    const bool F = false;

                                    void M(int p = T
                                                       ? F
                                                           ? 1
                                                           : 2
                                                       : 3,
                                           int q = 0)
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a parameter list whose first parameter has a conditional with a nested conditional in parentheses as its
    /// default value, written on one line, gets one parameter per line on the first pass
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-013")]
    [Requirement("FMT-PIPE-004")]
    public void ParameterListWithAParenthesizedNestedConditionalDefaultValueGetsOneParameterPerLineInOnePass()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 const bool T = true;
                                 const bool F = false;

                                 void M(int p = T ? (F ? 1 : 2) : 3, int q = 0)
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    const bool T = true;
                                    const bool F = false;

                                    void M(int p = T
                                                       ? (F
                                                              ? 1
                                                              : 2)
                                                       : 3,
                                           int q = 0)
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a complex element initializer whose second element is a conditional with a bare nested conditional,
    /// written on one line, gets one element per line on the first pass
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-022")]
    [Requirement("FMT-PIPE-004")]
    public void ComplexElementInitializerHoldingABareNestedConditionalGetsOneElementPerLineInOnePass()
    {
        // Arrange
        const string input = """
                             using System.Collections.Generic;

                             class C
                             {
                                 void M(bool a, bool b)
                                 {
                                     var m = new Dictionary<string, int> { { "a", a ? b ? 1 : 2 : 3 } };
                                 }
                             }
                             """;
        const string expected = """
                                using System.Collections.Generic;

                                class C
                                {
                                    void M(bool a, bool b)
                                    {
                                        var m = new Dictionary<string, int>
                                                {
                                                    {
                                                        "a",
                                                        a
                                                            ? b
                                                                ? 1
                                                                : 2
                                                            : 3
                                                    }
                                                };
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a complex element initializer whose second element is a conditional with a nested conditional in
    /// parentheses, written on one line, gets one element per line on the first pass
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-022")]
    [Requirement("FMT-PIPE-004")]
    public void ComplexElementInitializerHoldingAParenthesizedNestedConditionalGetsOneElementPerLineInOnePass()
    {
        // Arrange
        const string input = """
                             using System.Collections.Generic;

                             class C
                             {
                                 void M(bool a, bool b)
                                 {
                                     var m = new Dictionary<string, int> { { "a", a ? (b ? 1 : 2) : 3 } };
                                 }
                             }
                             """;
        const string expected = """
                                using System.Collections.Generic;

                                class C
                                {
                                    void M(bool a, bool b)
                                    {
                                        var m = new Dictionary<string, int>
                                                {
                                                    {
                                                        "a",
                                                        a
                                                            ? (b
                                                                   ? 1
                                                                   : 2)
                                                            : 3
                                                    }
                                                };
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a collection expression whose first element is a conditional with a bare nested conditional, written on
    /// one line, gets one element per line on the first pass
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-022")]
    [Requirement("FMT-PIPE-004")]
    public void CollectionExpressionHoldingABareNestedConditionalGetsOneElementPerLineInOnePass()
    {
        // Arrange
        const string input = """
                             using System.Collections.Generic;

                             class C
                             {
                                 void M(bool a, bool b)
                                 {
                                     int[] e = [a ? b ? 1 : 2 : 3, 4];
                                 }
                             }
                             """;
        const string expected = """
                                using System.Collections.Generic;

                                class C
                                {
                                    void M(bool a, bool b)
                                    {
                                        int[] e = [
                                                      a
                                                          ? b
                                                              ? 1
                                                              : 2
                                                          : 3,
                                                      4
                                                  ];
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example: a collection expression whose first element is a conditional with a nested
    /// conditional in parentheses, written on one line, gets one element per line on the first pass
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-022")]
    [Requirement("FMT-PIPE-004")]
    public void SpecExampleCollectionExpressionHoldingAParenthesizedNestedConditionalGetsOneElementPerLineInOnePass()
    {
        // Arrange
        const string input = """
                             using System.Collections.Generic;

                             class C
                             {
                                 void M(bool a, bool b)
                                 {
                                     int[] e = [a ? (b ? 1 : 2) : 3, 4];
                                 }
                             }
                             """;
        const string expected = """
                                using System.Collections.Generic;

                                class C
                                {
                                    void M(bool a, bool b)
                                    {
                                        int[] e = [
                                                      a
                                                          ? (b
                                                                 ? 1
                                                                 : 2)
                                                          : 3,
                                                      4
                                                  ];
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a collection expression whose only element is a conditional with a bare nested conditional, written on one
    /// line, puts the element and the closing bracket on lines of their own on the first pass
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-022")]
    [Requirement("FMT-PIPE-004")]
    public void CollectionExpressionWhoseOnlyElementHoldsABareNestedConditionalGetsItsElementOnALineOfItsOwnInOnePass()
    {
        // Arrange
        const string input = """
                             using System.Collections.Generic;

                             class C
                             {
                                 void M(bool a, bool b)
                                 {
                                     int[] e = [a ? b ? 1 : 2 : 3];
                                 }
                             }
                             """;
        const string expected = """
                                using System.Collections.Generic;

                                class C
                                {
                                    void M(bool a, bool b)
                                    {
                                        int[] e = [
                                                      a
                                                          ? b
                                                              ? 1
                                                              : 2
                                                          : 3
                                                  ];
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a collection expression whose only element is a conditional with a nested conditional in parentheses,
    /// written on one line, puts the element and the closing bracket on lines of their own on the first pass
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-022")]
    [Requirement("FMT-PIPE-004")]
    public void CollectionExpressionWhoseOnlyElementHoldsAParenthesizedNestedConditionalGetsItsElementOnALineOfItsOwnInOnePass()
    {
        // Arrange
        const string input = """
                             using System.Collections.Generic;

                             class C
                             {
                                 void M(bool a, bool b)
                                 {
                                     int[] e = [a ? (b ? 1 : 2) : 3];
                                 }
                             }
                             """;
        const string expected = """
                                using System.Collections.Generic;

                                class C
                                {
                                    void M(bool a, bool b)
                                    {
                                        int[] e = [
                                                      a
                                                          ? (b
                                                                 ? 1
                                                                 : 2)
                                                          : 3
                                                  ];
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an accessor list whose accessor carries an attribute holding a conditional with a bare nested
    /// conditional, written on one line, is laid out over several lines on the first pass: the spread conditional leaves the
    /// declaration over several lines, so the list puts its braces and each accessor and attribute list on lines of their own
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-018")]
    [Requirement("FMT-BREAK-024")]
    [Requirement("FMT-PIPE-004")]
    public void AccessorListWhoseAccessorAttributeHoldsABareNestedConditionalIsLaidOutOverSeveralLinesInOnePass()
    {
        // Arrange
        const string input = """
                             using System;

                             [AttributeUsage(AttributeTargets.All)]
                             class AAttribute : Attribute
                             {
                                 public AAttribute(int x)
                                 {
                                 }
                             }

                             class C
                             {
                                 const bool T = true;
                                 const bool F = false;

                                 int Q { get; [A(T ? F ? 1 : 2 : 3)] set; }
                             }
                             """;
        const string expected = """
                                using System;

                                [AttributeUsage(AttributeTargets.All)]
                                class AAttribute : Attribute
                                {
                                    public AAttribute(int x)
                                    {
                                    }
                                }

                                class C
                                {
                                    const bool T = true;
                                    const bool F = false;

                                    int Q
                                    {
                                        get;
                                        [A(T
                                               ? F
                                                   ? 1
                                                   : 2
                                               : 3)]
                                        set;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an accessor list whose accessor carries an attribute holding a conditional with a parenthesized nested
    /// conditional, written on one line, is laid out over several lines on the first pass: the spread conditional leaves the
    /// declaration over several lines, so the list puts its braces and each accessor and attribute list on lines of their own
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-018")]
    [Requirement("FMT-BREAK-024")]
    [Requirement("FMT-PIPE-004")]
    public void AccessorListWhoseAccessorAttributeHoldsAParenthesizedNestedConditionalIsLaidOutOverSeveralLinesInOnePass()
    {
        // Arrange
        const string input = """
                             using System;

                             [AttributeUsage(AttributeTargets.All)]
                             class AAttribute : Attribute
                             {
                                 public AAttribute(int x)
                                 {
                                 }
                             }

                             class C
                             {
                                 const bool T = true;
                                 const bool F = false;

                                 int Q { get; [A(T ? (F ? 1 : 2) : 3)] set; }
                             }
                             """;
        const string expected = """
                                using System;

                                [AttributeUsage(AttributeTargets.All)]
                                class AAttribute : Attribute
                                {
                                    public AAttribute(int x)
                                    {
                                    }
                                }

                                class C
                                {
                                    const bool T = true;
                                    const bool F = false;

                                    int Q
                                    {
                                        get;
                                        [A(T
                                               ? (F
                                                      ? 1
                                                      : 2)
                                               : 3)]
                                        set;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    #endregion // Methods
}