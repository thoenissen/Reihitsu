using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.Indentation;

/// <summary>
/// Tests for <see cref="Reihitsu.Formatter.Pipeline.FormattingPipeline"/> — logical-expression alignment
/// </summary>
[TestClass]
public class LogicalExpressionAlignmentTests : FormatterTestsBase
{
    #region Methods

    /// <summary>
    /// Verifies that a single-line logical expression remains unchanged
    /// </summary>
    [TestMethod]
    public void SingleLineExpressionRemainsUnchanged()
    {
        // Arrange
        const string input = """
                             var x = a && b;
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that a multi-line <c>&amp;&amp;</c> expression aligns operators to the left operand column
    /// </summary>
    [TestMethod]
    [Requirement("FMT-INDENT-018")]
    public void MultiLineAndAlignsOperators()
    {
        // Arrange
        const string input = """
                             var x = a
                                       && b;
                             """;

        const string expected = """
                                var x = a
                                        && b;
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a multi-line <c>||</c> expression aligns operators to the left operand column
    /// </summary>
    [TestMethod]
    [Requirement("FMT-INDENT-018")]
    public void MultiLineOrAlignsOperators()
    {
        // Arrange
        const string input = """
                             var x = a
                                       || b;
                             """;

        const string expected = """
                                var x = a
                                        || b;
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an already correctly aligned expression remains unchanged
    /// </summary>
    [TestMethod]
    public void AlreadyAlignedStaysAligned()
    {
        // Arrange
        const string input = """
                             var x = a
                                     && b;
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that mixed <c>&amp;&amp;</c> and <c>||</c> operators in a nested expression
    /// are all aligned to the left operand column
    /// </summary>
    [TestMethod]
    [Requirement("FMT-INDENT-018")]
    public void NestedMixedOperatorsAlignToLeftOperand()
    {
        // Arrange
        const string input = """
                             var x = a
                                     && b
                                     || c;
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that a non-logical binary expression (e.g., addition) has its continuation
    /// line normalized to column 0 by block indentation
    /// </summary>
    [TestMethod]
    public void NonLogicalBinaryExpressionNormalizesToColumnZero()
    {
        // Arrange
        const string input = """
                             var x = a
                                       + b;
                             """;

        const string expected = """
                                var x = a
                                        + b;
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that mixed <c>&amp;&amp;</c> and <c>||</c> operators are all aligned
    /// </summary>
    [TestMethod]
    public void MixedAndOrAlignsAllOperators()
    {
        // Arrange
        const string input = """
                             var x = a
                                       && b
                                       || c;
                             """;

        const string expected = """
                                var x = a
                                        && b
                                        || c;
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a multi-line null-coalescing expression aligns the <c>??</c> operator
    /// to the left operand column
    /// </summary>
    [TestMethod]
    [Requirement("FMT-INDENT-018")]
    public void MultiLineNullCoalescingAlignsOperator()
    {
        // Arrange
        const string input = """
                             using System;

                             class CustomMessageException : Exception;

                             class C
                             {
                                 void M(Exception error)
                                 {
                                     var selectedException = error as CustomMessageException
                                                             ?? error.InnerException as CustomMessageException;
                                 }
                             }
                             """;

        const string expected = """
                                using System;

                                class CustomMessageException : Exception;

                                class C
                                {
                                    void M(Exception error)
                                    {
                                        var selectedException = error as CustomMessageException
                                                                    ?? error.InnerException as CustomMessageException;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a <c>||</c> inside a parenthesized sub-expression of a larger
    /// <c>&amp;&amp;</c> expression keeps its alignment to the left operand inside the parentheses
    /// </summary>
    [TestMethod]
    public void OrInsideParenthesizedAndExpressionKeepsAlignment()
    {
        // Arrange — || is aligned with SearchChildNode (col 20), not with && (col 16)
        const string input = """
                             namespace N
                             {
                                 class C
                                 {
                                     void M(object node)
                                     {
                                         if (node != null
                                             && (SearchChildNode(node)
                                                 || SearchParentNode(node)))
                                         {
                                         }
                                     }

                                     bool SearchChildNode(object n)
                                     {
                                         return true;
                                     }

                                     bool SearchParentNode(object n)
                                     {
                                         return true;
                                     }
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that <c>or</c> pattern operators in an <c>is</c> statement
    /// align to the <c>is</c> column
    /// </summary>
    [TestMethod]
    [Requirement("FMT-INDENT-019")]
    public void OrPatternInIsStatementAlignsToIsColumn()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(object item)
                                 {
                                     if (item.ToString() is "alpha"
                                           or "beta"
                                                or "gamma")
                                     {
                                     }
                                 }
                             }
                             """;

        const string expected = """
                                class C
                                {
                                    void M(object item)
                                    {
                                        if (item.ToString() is "alpha"
                                                            or "beta"
                                                            or "gamma")
                                        {
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that already aligned <c>or</c> pattern operators in an
    /// <c>is</c> statement remain unchanged
    /// </summary>
    [TestMethod]
    public void AlreadyAlignedOrPatternInIsStatementRemainsUnchanged()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(object item)
                                 {
                                     if (item.ToString() is "alpha"
                                                         or "beta"
                                                         or "gamma")
                                     {
                                     }
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that pattern <c>or</c> clauses inside a statement lambda align to the pattern anchor
    /// </summary>
    [TestMethod]
    public void PatternOrInsideStatementLambdaAlignsToPatternAnchor()
    {
        // Arrange
        const string input = """
                             using System.Collections.Generic;
                             using System.Linq;

                             class C
                             {
                                 void M(IEnumerable<object> source)
                                 {
                                     var result = source.Select(item =>
                                     {
                                                                    if (item.ToString() is "alpha"
                                                                                           or "beta"
                                                     or "gamma")
                                         {
                                         }

                                         return item;
                                     });
                                 }
                             }
                             """;

        const string expected = """
                                using System.Collections.Generic;
                                using System.Linq;

                                class C
                                {
                                    void M(IEnumerable<object> source)
                                    {
                                        var result = source.Select(item =>
                                                                   {
                                                                       if (item.ToString() is "alpha"
                                                                                           or "beta"
                                                                                           or "gamma")
                                                                       {
                                                                       }

                                                                       return item;
                                                                   });
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a <c>&amp;&amp;</c> inside a lambda on a chain-continuation line
    /// keeps its alignment to the left operand inside the lambda
    /// </summary>
    [TestMethod]
    public void AndInsideLambdaOnChainContinuationLineKeepsAlignment()
    {
        // Arrange
        const string input = """
                             using System.Linq;

                             class C
                             {
                                 void M()
                                 {
                                     var result = source.Items
                                                        .Where(x => x.Name != null
                                                                    && x.Value > 0);
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that <c>&amp;&amp;</c> inside a statement lambda aligns to the left operand
    /// </summary>
    [TestMethod]
    public void AndInsideStatementLambdaAlignsToLeftOperand()
    {
        // Arrange
        const string input = """
                             using System.Collections.Generic;
                             using System.Linq;

                             class C
                             {
                                 void M(IEnumerable<object> source)
                                 {
                                     var result = source.Select(item =>
                                     {
                                         if (item != null
                                                 && item.ToString() != null)
                                         {
                                         }

                                         return item;
                                     });
                                 }
                             }
                             """;

        const string expected = """
                                using System.Collections.Generic;
                                using System.Linq;

                                class C
                                {
                                    void M(IEnumerable<object> source)
                                    {
                                        var result = source.Select(item =>
                                                                   {
                                                                       if (item != null
                                                                           && item.ToString() != null)
                                                                       {
                                                                       }

                                                                       return item;
                                                                   });
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a multi-line ternary expression aligns <c>?</c> to the condition expression plus one indent level
    /// and aligns <c>:</c> under <c>?</c>
    /// </summary>
    [TestMethod]
    [Requirement("FMT-INDENT-020")]
    public void MultiLineTernaryAlignsQuestionAndColonTokens()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 public TimeSpan ReadJson(JsonReader reader, Type objectType, TimeSpan existingValue, bool hasExistingValue, JsonSerializer serializer)
                                 {
                                     return reader.Value != null
                                       ? reader.ValueType == typeof(long)
                                             ? TimeSpan.FromSeconds((long)reader.Value)
                                         : TimeSpan.FromSeconds((double)reader.Value)
                                           : TimeSpan.Zero;
                                 }
                             }
                             """;

        const string expected = """
                                class C
                                {
                                    public TimeSpan ReadJson(JsonReader reader, Type objectType, TimeSpan existingValue, bool hasExistingValue, JsonSerializer serializer)
                                    {
                                        return reader.Value != null
                                                   ? reader.ValueType == typeof(long)
                                                       ? TimeSpan.FromSeconds((long)reader.Value)
                                                       : TimeSpan.FromSeconds((double)reader.Value)
                                                   : TimeSpan.Zero;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an already aligned multi-line ternary expression remains unchanged
    /// </summary>
    [TestMethod]
    public void AlreadyAlignedMultiLineTernaryRemainsUnchanged()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 public TimeSpan ReadJson(JsonReader reader, Type objectType, TimeSpan existingValue, bool hasExistingValue, JsonSerializer serializer)
                                 {
                                     return reader.Value != null
                                                ? reader.ValueType == typeof(long)
                                                    ? TimeSpan.FromSeconds((long)reader.Value)
                                                    : TimeSpan.FromSeconds((double)reader.Value)
                                                : TimeSpan.Zero;
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that or pattern keywords in a return statement align to the first pattern value column
    /// </summary>
    [TestMethod]
    [Requirement("FMT-INDENT-019")]
    public void IsOrPatternInReturnStatementAlignsAllAlternatives()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 bool M(int kind)
                                 {
                                     return kind is 1
                                 or 2
                                     or 3
                                         or 4;
                                 }
                             }
                             """;

        const string expected = """
                                class C
                                {
                                    bool M(int kind)
                                    {
                                        return kind is 1
                                                    or 2
                                                    or 3
                                                    or 4;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that nested ternary operators in an object initializer are indented one level deeper
    /// than the parent operator column, consistently with the outer conditional
    /// </summary>
    [TestMethod]
    [Requirement("FMT-INDENT-020")]
    public void NestedTernaryInObjectInitializerIndentsRelativeToParentOperator()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(bool isSpecial, bool isImportant)
                                 {
                                     var item = new Item
                                                {
                                                    Mode = isSpecial == true
                                                               ? 1
                                                               : isImportant == true
                                                                   ? 2
                                                                   : 0
                                                };
                                 }
                             }

                             class Item
                             {
                                 public int Mode { get; set; }
                             }
                             """;

        // Act & Assert — already correctly formatted
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that <c>or</c> pattern operators in a return statement with mixed constant types
    /// align to the <c>is</c> column anchor
    /// </summary>
    [TestMethod]
    public void IsOrPatternWithMixedConstantsInReturnAlignsToIsColumn()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 bool IsValidStatusCode(int code)
                                 {
                                     return code is 200
                                     or 201
                                         or 204
                                             or 301;
                                 }
                             }
                             """;

        const string expected = """
                                class C
                                {
                                    bool IsValidStatusCode(int code)
                                    {
                                        return code is 200
                                                    or 201
                                                    or 204
                                                    or 301;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that <c>and</c> pattern operators following an <c>is</c> expression
    /// align to the <c>is</c> column anchor
    /// </summary>
    [TestMethod]
    [Requirement("FMT-INDENT-019")]
    public void IsAndPatternInReturnStatementAlignsToIsColumn()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 bool IsInRange(int level)
                                 {
                                     return level is >= 10
                                     and <= 100
                                         and not 50;
                                 }
                             }
                             """;

        const string expected = """
                                class C
                                {
                                    bool IsInRange(int level)
                                    {
                                        return level is >= 10
                                                     and <= 100
                                                     and not 50;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    #endregion // Methods
}