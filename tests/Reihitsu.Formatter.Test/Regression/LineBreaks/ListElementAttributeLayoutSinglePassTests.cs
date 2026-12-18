using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.LineBreaks;

/// <summary>
/// Indexer, argument, and parameter lists whose elements change their line span through attribute formatting settle
/// in a single formatter pass: the list layout decision sees the elements as attribute formatting emits them
/// </summary>
[TestClass]
public class ListElementAttributeLayoutSinglePassTests : FormatterTestsBase
{
    #region Methods

    /// <summary>
    /// Verifies that an indexer argument whose lambda parameter carries split attribute lists is merged and collapsed in a single pass
    /// </summary>
    [TestMethod]
    public void IndexerLambdaParameterWithSplitAttributeListsSettlesInOnePass()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                     var v = this[([A]
                                                   [B] int x) => x,
                                                  1];
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M()
                                    {
                                        var v = this[([A, B] int x) => x, 1];
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an indexer argument whose lambda parameter attribute list only needs to move onto the parameter's line is collapsed in a single pass
    /// </summary>
    [TestMethod]
    public void IndexerLambdaParameterAttributePlacementSettlesInOnePass()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                     var v = this[([A]
                                                   int x) => x,
                                                  1];
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M()
                                    {
                                        var v = this[([A] int x) => x, 1];
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an indexer list is collapsed in a single pass around a lambda whose attribute list stays on its line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-027")]
    [Requirement("FMT-BREAK-014")]
    public void IndexerLambdaAttributeOnItsLineKeepsCollapsedList()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                     var v = this[[A] (x) => x,
                                                  1];
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M()
                                    {
                                        var v = this[[A] (x) => x, 1];
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an indexer list collapses in a single pass around an argument call that holds an attributed lambda, which stays on one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-027")]
    [Requirement("FMT-BREAK-014")]
    public void IndexerArgumentCallWithAttributedLambdaCollapsesIndexerInOnePass()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                     var v = this[N([A] (x) => x, 1),
                                                  2];
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M()
                                    {
                                        var v = this[N([A] (x) => x, 1), 2];
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the closing bracket of an indexer list joins its last argument, an argument call that holds an attributed lambda, in a single pass
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-027")]
    public void IndexerArgumentCallWithAttributedLambdaJoinsClosingBracketInOnePass()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                     var v = this[N([A] (x) => x, 1)
                                                 ];
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M()
                                    {
                                        var v = this[N([A] (x) => x, 1)];
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the first argument of an indexer list, an argument call that holds an attributed lambda, joins its opening bracket in a single pass
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-027")]
    public void IndexerArgumentCallWithAttributedLambdaJoinsOpeningBracketInOnePass()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                     var v = this[
                                         N([A] (x) => x, 1)];
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M()
                                    {
                                        var v = this[N([A] (x) => x, 1)];
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an implicit element access in an object initializer collapses in a single pass around an argument call that holds an attributed lambda
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-027")]
    [Requirement("FMT-BREAK-014")]
    public void ImplicitElementAccessArgumentCallWithAttributedLambdaCollapsesInOnePass()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                     var d = new D
                                     {
                                         [N([A] (x) => x, 1),
                                          2] = 3
                                     };
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M()
                                    {
                                        var d = new D
                                                {
                                                    [N([A] (x) => x, 1), 2] = 3
                                                };
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an outer indexer list collapses in the same pass as an inner indexer list whose lambda parameter carries split attribute lists
    /// </summary>
    [TestMethod]
    public void NestedIndexersWithLambdaParameterSplitAttributeListsSettleInOnePass()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                     var v = a[b[([A]
                                                   [B] int x) => x,
                                                 1],
                                               2];
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M()
                                    {
                                        var v = a[b[([A, B] int x) => x, 1], 2];
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an indexer list collapses in one pass when its lambda argument's parameter list also breaks after the opening parenthesis
    /// </summary>
    [TestMethod]
    public void IndexerLambdaParameterListBreakAfterOpenParenthesisSettlesInOnePass()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                     var v = this[(
                                                   [A]
                                                   [B] int x) => x,
                                                  1];
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M()
                                    {
                                        var v = this[([A, B] int x) => x, 1];
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an indexer list collapses in one pass when its lambda argument's parameter list also breaks before the closing parenthesis
    /// </summary>
    [TestMethod]
    public void IndexerLambdaParameterListBreakBeforeCloseParenthesisSettlesInOnePass()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                     var v = this[([A]
                                                   [B] int x
                                                  ) => x,
                                                  1];
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M()
                                    {
                                        var v = this[([A, B] int x) => x, 1];
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a conditional expression stays on one line when the indexer list inside it collapses in the same pass
    /// </summary>
    [TestMethod]
    public void TernaryWithIndexerLambdaParameterSplitAttributeListsStaysOnOneLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                     var v = flag ? this[([A]
                                                          [B] int y) => y,
                                                         1] : 0;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M()
                                    {
                                        var v = flag ? this[([A, B] int y) => y, 1] : 0;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an outer indexer list collapses in the same pass as the wrapped inner indexer list it contains
    /// </summary>
    [TestMethod]
    public void NestedIndexersWithoutAttributesSettleInOnePass()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                     var v = a[b[1,
                                                 2],
                                               3];
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M()
                                    {
                                        var v = a[b[1, 2], 3];
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the list of a conditional element access is joined in the same pass as the indexer list nested in it, whose
    /// join leaves no argument of the outer list spanning several lines
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-014")]
    public void ConditionalElementAccessJoinsWrappedArgumentsWhenNestedIndexerCollapses()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                     var v = a?[b[1,
                                                  2],
                                                3];
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M()
                                    {
                                        var v = a?[b[1, 2], 3];
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an argument list around a lambda whose attribute list stays on its line stays on one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-027")]
    [Requirement("FMT-BREAK-013")]
    public void ArgumentLambdaAttributeKeepsArgumentsOnOneLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                     N([A] (x) => x, 1);
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that a lambda's attribute list with several attributes is not split, so the argument list around it stays on one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-029")]
    [Requirement("FMT-BREAK-027")]
    public void ArgumentLambdaAttributeListWithSeveralAttributesKeepsArgumentsOnOneLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                     N([A, B] (x) => x, 1);
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that a minimal-API style call with an attributed lambda stays on one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-027")]
    [Requirement("FMT-BREAK-013")]
    public void MinimalApiAttributedLambdaStaysOnOneLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                     app.MapGet("/", [Authorize] () => "x");
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that an argument whose attribute lists stay on one line after attribute formatting does not split the argument list
    /// </summary>
    [TestMethod]
    public void ArgumentLambdaParameterAttributeOnOneLineKeepsArgumentsOnOneLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                     N(([A] int x) => x, 1);
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that a single attributed lambda argument stays on the line of its call
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-027")]
    public void SingleArgumentLambdaAttributeKeepsSingleArgumentLayout()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                     N([A] (x) => x);
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that a parameter list whose default value is an attributed lambda stays on one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-027")]
    [Requirement("FMT-BREAK-013")]
    public void ParameterDefaultLambdaAttributeKeepsParametersOnOneLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(Func<int, int> f = [A] (x) => x, int y = 0)
                                 {
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that a parameter list whose only line break stood between split attribute lists returns to one line once the
    /// lists are merged onto the parameter's line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-062")]
    public void ParameterListWithSplitAttributeListsReturnsToOneLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M([A]
                                        [B] int x, int y)
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M([A, B] int x, int y)
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that record positional parameters with split attribute lists keep one parameter per line
    /// </summary>
    [TestMethod]
    public void RecordParametersWithSplitAttributeListsStayOnePerLine()
    {
        // Arrange
        const string input = """
                             record Example([A]
                                            [B]
                                            int T,
                                            [A]
                                            [B]
                                            int U);
                             """;
        const string expected = """
                                record Example([A, B] int T,
                                               [A, B] int U);
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    #endregion // Methods
}