using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.Structural;

/// <summary>
/// Tests for <see cref="Reihitsu.Formatter.Pipeline.FormattingPipeline"/> — switch-case brace insertion
/// </summary>
[TestClass]
public class SwitchCaseBracesTests : FormatterTestsBase
{
    #region Methods

    /// <summary>
    /// Verifies that braces are correctly added around multi-statement type-pattern switch sections
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SWITCH-002")]
    [Requirement("FMT-SWITCH-006")]
    public void TypePatternCaseWithMultipleStatementsAddsBracesCorrectly()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 bool M(object value)
                                 {
                                     var current = value;

                                     while (current != null)
                                     {
                                         switch (current)
                                         {
                                             case string:
                                             case int:
                                                 current = current.ToString();
                                                 continue;
                                             case bool:
                                             case double:
                                                 return true;
                                         }

                                         break;
                                     }

                                     return false;
                                 }
                             }
                             """;

        const string expected = """
                                class C
                                {
                                    bool M(object value)
                                    {
                                        var current = value;

                                        while (current != null)
                                        {
                                            switch (current)
                                            {
                                                case string:
                                                case int:
                                                    {
                                                        current = current.ToString();

                                                        continue;
                                                    }

                                                case bool:
                                                case double:
                                                    {
                                                        return true;
                                                    }
                                            }

                                            break;
                                        }

                                        return false;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that when braces are added, the break statement is placed outside the block
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SWITCH-002")]
    [Requirement("FMT-SWITCH-003")]
    public void BreakStatementIsPlacedOutsideBracesBlock()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int x)
                                 {
                                     switch (x)
                                     {
                                         case 1:
                                             Alpha();
                                             Beta();
                                             break;
                                         case 2:
                                             Gamma();
                                             Delta();
                                             break;
                                     }
                                 }
                             }
                             """;

        const string expected = """
                                class C
                                {
                                    void M(int x)
                                    {
                                        switch (x)
                                        {
                                            case 1:
                                                {
                                                    Alpha();
                                                    Beta();
                                                }
                                                break;

                                            case 2:
                                                {
                                                    Gamma();
                                                    Delta();
                                                }
                                                break;
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that when braces are added and the case ends with return instead of break,
    /// the return stays inside the block
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SWITCH-002")]
    public void ReturnStatementRemainsInsideBracesBlock()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int M(int x)
                                 {
                                     switch (x)
                                     {
                                         case 1:
                                             var a = 1;
                                             Console.Write(a);
                                             return a;
                                         case 2:
                                             var b = 2;
                                             Console.Write(b);
                                             return b;
                                     }

                                     return 0;
                                 }
                             }
                             """;

        const string expected = """
                                class C
                                {
                                    int M(int x)
                                    {
                                        switch (x)
                                        {
                                            case 1:
                                                {
                                                    var a = 1;
 
                                                    Console.Write(a);

                                                    return a;
                                                }

                                            case 2:
                                                {
                                                    var b = 2;
 
                                                    Console.Write(b);

                                                    return b;
                                                }
                                        }

                                        return 0;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies under LF and CRLF that a statement followed by return receives braces and remains
    /// unchanged on a second formatting pass
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SWITCH-001")]
    [Requirement("FMT-SWITCH-003")]
    public void StatementFollowedByReturnAddsBracesAndIsIdempotent()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int M(int value)
                                 {
                                     switch (value)
                                     {
                                         case 1:
                                             var result = 1;

                                             return result;

                                         default:
                                             return 0;
                                     }
                                 }
                             }
                             """;

        const string expected = """
                                class C
                                {
                                    int M(int value)
                                    {
                                        switch (value)
                                        {
                                            case 1:
                                                {
                                                    var result = 1;

                                                    return result;
                                                }

                                            default:
                                                {
                                                    return 0;
                                                }
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies under LF and CRLF that a statement followed by throw receives braces and remains
    /// unchanged on a second formatting pass
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SWITCH-001")]
    [Requirement("FMT-SWITCH-003")]
    public void StatementFollowedByThrowAddsBracesAndIsIdempotent()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int M(int value)
                                 {
                                     switch (value)
                                     {
                                         case 1:
                                             var exception = new Exception();

                                             throw exception;

                                         default:
                                             return 0;
                                     }
                                 }
                             }
                             """;

        const string expected = """
                                class C
                                {
                                    int M(int value)
                                    {
                                        switch (value)
                                        {
                                            case 1:
                                                {
                                                    var exception = new Exception();

                                                    throw exception;
                                                }

                                            default:
                                                {
                                                    return 0;
                                                }
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the label trailing comment and the first statement's leading comment are
    /// preserved when braces are added to a switch section
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SWITCH-007")]
    public void LabelAndLeadingCommentsArePreservedWhenAddingBraces()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int value)
                                 {
                                     switch (value)
                                     {
                                         case 1: // note
                                             // explain
                                             DoWork();
                                             Another();
                                             break;
                                     }
                                 }
                             }
                             """;

        const string expected = """
                                class C
                                {
                                    void M(int value)
                                    {
                                        switch (value)
                                        {
                                            case 1: // note
                                                {
                                                    // explain
                                                    DoWork();
                                                    Another();
                                                }
                                                break;
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a trailing comment on the last block statement is preserved when braces are added
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SWITCH-007")]
    public void TrailingStatementCommentIsPreservedWhenAddingBraces()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int value)
                                 {
                                     switch (value)
                                     {
                                         case 1:
                                             DoWork();
                                             Another(); // trailing
                                             break;
                                     }
                                 }
                             }
                             """;

        const string expected = """
                                class C
                                {
                                    void M(int value)
                                    {
                                        switch (value)
                                        {
                                            case 1:
                                                {
                                                    DoWork();
                                                    Another(); // trailing
                                                }
                                                break;
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a switch section whose body contains a multi-line switch expression is wrapped
    /// in braces, with the remaining sections braced consistently
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SWITCH-001")]
    [Requirement("FMT-SWITCH-005")]
    public void CaseContainingMultiLineSwitchExpressionAddsBraces()
    {
        // Arrange
        const string input = """
                             internal class TestClass
                             {
                                 string Check(int x, int y)
                                 {
                                     switch (x)
                                     {
                                         case 1:
                                             return y switch
                                             {
                                                 1 => "a",
                                                 _ => "b"
                                             };
                                         default:
                                             return "c";
                                     }
                                 }
                             }
                             """;

        const string expected = """
                                internal class TestClass
                                {
                                    string Check(int x, int y)
                                    {
                                        switch (x)
                                        {
                                            case 1:
                                                {
                                                    return y switch
                                                           {
                                                               1 => "a",
                                                               _ => "b"
                                                           };
                                                }

                                            default:
                                                {
                                                    return "c";
                                                }
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// No braces should be added to a switch section that contains no statements
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SWITCH-006")]
    [Requirement("FMT-SWITCH-008")]
    public void EmptyCasedShouldNotBeChanged()
    {
        // Arrange
        const string input = """
                             internal class TestClass
                             {
                                 void Check(int x, int y)
                                 {
                                     switch (x)
                                     {
                                         case 1:
                                         case 2:
                                             break;

                                         default:
                                             {
                                                 Console.WriteLine("Default case");
                                             }
                                             break;
                                     }
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input, input);
    }

    #endregion // Methods
}