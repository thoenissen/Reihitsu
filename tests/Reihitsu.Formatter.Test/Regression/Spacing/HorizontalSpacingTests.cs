using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.Spacing;

/// <summary>
/// Tests for <see cref="Reihitsu.Formatter.Pipeline.FormattingPipeline"/>
/// </summary>
[TestClass]
public class HorizontalSpacingTests : FormatterTestsBase
{
    #region Methods

    /// <summary>
    /// Verifies that a single space is ensured around the binary plus operator
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-010")]
    public void BinaryOperatorPlusEnsuresSingleSpace()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int a, int b)
                                 {
                                     var y = a+b;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int a, int b)
                                    {
                                        var y = a + b;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a single space is ensured around the binary minus operator
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-010")]
    public void BinaryOperatorMinusEnsuresSingleSpace()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int a, int b)
                                 {
                                     var y = a-b;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int a, int b)
                                    {
                                        var y = a - b;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a single space is ensured around the simple assignment operator
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-010")]
    public void AssignmentOperatorEnsuresSingleSpace()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                     int x;
                                     x=1;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M()
                                    {
                                        int x;
                                        x = 1;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a single space is ensured around compound assignment operators
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-010")]
    public void CompoundAssignmentEnsuresSingleSpace()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                     int x = 0;
                                     x+=1;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M()
                                    {
                                        int x = 0;
                                        x += 1;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a single space is ensured around the equals sign in a variable declaration
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-010")]
    public void EqualsValueClauseEnsuresSingleSpace()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                     var x=1;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M()
                                    {
                                        var x = 1;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a space is ensured after a comma token
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-008")]
    public void CommaTokenEnsuresSpaceAfter()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int a,int b)
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int a, int b)
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that multidimensional array creations get a space after commas
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-008")]
    public void MultidimensionalArrayCreationEnsuresSpaceAfterComma()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int originalLength, int formattedLength)
                                 {
                                     var table = new int[originalLength + 1,formattedLength + 1];
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int originalLength, int formattedLength)
                                    {
                                        var table = new int[originalLength + 1, formattedLength + 1];
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a space is ensured after semicolons inside a for-statement header
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-011")]
    public void SemicolonInForEnsuresSpaceAfter()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                     for (int i = 0;i < 10;i++)
                                     {
                                     }
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M()
                                    {
                                        for (int i = 0; i < 10; i++)
                                        {
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that semicolons outside a for-statement are not modified
    /// </summary>
    [TestMethod]
    public void SemicolonOutsideForNoChange()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                     int x = 1;
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that a space is ensured after the <c>if</c> keyword
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-012")]
    public void IfKeywordEnsuresSpaceAfter()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(bool x)
                                 {
                                     if(x)
                                     {
                                     }
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(bool x)
                                    {
                                        if (x)
                                        {
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a space is ensured after the <c>for</c> keyword
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-012")]
    public void ForKeywordEnsuresSpaceAfter()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                     for(int i = 0; i < 10; i++)
                                     {
                                     }
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M()
                                    {
                                        for (int i = 0; i < 10; i++)
                                        {
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a space is ensured after the <c>foreach</c> keyword
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-012")]
    public void ForEachKeywordEnsuresSpaceAfter()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int[] items)
                                 {
                                     foreach(var x in items)
                                     {
                                     }
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int[] items)
                                    {
                                        foreach (var x in items)
                                        {
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a space is ensured after the <c>while</c> keyword
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-012")]
    public void WhileKeywordEnsuresSpaceAfter()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(bool x)
                                 {
                                     while(x)
                                     {
                                     }
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(bool x)
                                    {
                                        while (x)
                                        {
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a space is ensured after the <c>return</c> keyword before an expression
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-012")]
    public void ReturnKeywordEnsuresSpaceAfter()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int M(int x)
                                 {
                                     return(x);
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int M(int x)
                                    {
                                        return (x);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that no space is added after the <c>return</c> keyword when followed by a semicolon
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-012")]
    public void ReturnKeywordBeforeSemicolonNoSpace()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                     return;
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that no space is added after the <c>throw</c> keyword when followed by a semicolon
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-012")]
    public void ThrowKeywordBeforeSemicolonNoSpace()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                     try
                                     {
                                     }
                                     catch
                                     {
                                         throw;
                                     }
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that the <c>new</c> keyword does not add a space before <c>(</c> in target-typed new expressions
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-012")]
    public void NewKeywordDoesNotAddSpaceBeforeParenInTargetTypedNew()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                     object x = new();
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that a space is ensured after the <c>new</c> keyword when followed by a type name
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-012")]
    public void NewKeywordEnsuresSpaceBeforeTypeName()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                     var x = new object();
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that anonymous type creation in a local variable is spaced correctly
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-010")]
    public void AnonymousTypeLocalVariableEnsuresSpacing()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                     var person = new
                                     {
                                         FirstName="Max",
                                         LastName="Mustermann"
                                     };
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M()
                                    {
                                        var person = new
                                                     {
                                                         FirstName = "Max",
                                                         LastName = "Mustermann"
                                                     };
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that anonymous type creation in a LINQ <c>Select</c> projection is spaced correctly
    /// </summary>
    [TestMethod]
    public void AnonymousTypeInLinqSelectEnsuresSpacing()
    {
        // Arrange
        const string input = """
                             using System.Linq;

                             class C
                             {
                                 void M(int[] items)
                                 {
                                     var result = items.Select(x => new
                                     {
                                         Value=x,
                                         Text=x.ToString()
                                     });
                                 }
                             }
                             """;
        const string expected = """
                                using System.Linq;

                                class C
                                {
                                    void M(int[] items)
                                    {
                                        var result = items.Select(x => new
                                                                       {
                                                                           Value = x,
                                                                           Text = x.ToString()
                                                                       });
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that inferred anonymous type members are spaced correctly
    /// </summary>
    [TestMethod]
    public void AnonymousTypeWithInferredMembersEnsuresSpacing()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                     var firstName = "Max";
                                     var lastName = "Mustermann";
                                     var person = new
                                     {
                                         firstName,
                                         lastName
                                     };
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M()
                                    {
                                        var firstName = "Max";
                                        var lastName = "Mustermann";
                                        var person = new
                                                     {
                                                         firstName,
                                                         lastName
                                                     };
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that explicit anonymous type member names are spaced correctly
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-010")]
    public void AnonymousTypeWithExplicitMemberNamesEnsuresSpacing()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                     var firstName = "Max";
                                     var person = new
                                                  {
                                                      Name=firstName
                                                  };
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M()
                                    {
                                        var firstName = "Max";
                                        var person = new
                                                     {
                                                         Name = firstName
                                                     };
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a space after an opening parenthesis is removed
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-004")]
    public void OpenParenRemovesSpaceAfter()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M( int x)
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int x)
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a space before a closing parenthesis is removed
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-004")]
    public void CloseParenRemovesSpaceBefore()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int x )
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int x)
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that multiple consecutive spaces are normalized to a single space
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-002")]
    public void MultipleSpacesNormalizedToSingle()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int a, int b)
                                 {
                                     var y = a  +  b;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int a, int b)
                                    {
                                        var y = a + b;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a multi-line binary expression is not modified by horizontal spacing
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-001")]
    public void MultiLineExpressionNoSpacingChange()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int a, int b)
                                 {
                                     var y = a
                                             + b;
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that already correctly spaced code is not modified
    /// </summary>
    [TestMethod]
    public void AlreadyCorrectSpacingNoChange()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int a, int b)
                                 {
                                     var y = a + b;
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that the space between new and () in a generic constraint is removed
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-012")]
    public void NewConstraintSpaceRemoved()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 T M<T>()
                                     where T : new ()
                                 {
                                     return new T();
                                 }
                             }
                             """;

        const string expected = """
                                class C
                                {
                                    T M<T>()
                                        where T : new()
                                    {
                                        return new T();
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the space between a unary minus and a negated operand is kept so the tokens do not glue into a pre-decrement
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-007")]
    public void NestedUnaryMinusKeepsSpace()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int x)
                                 {
                                     var y = - -x;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int x)
                                    {
                                        var y = - -x;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the space between a unary plus and a positively signed operand is kept so the tokens do not glue into a pre-increment
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-007")]
    public void NestedUnaryPlusKeepsSpace()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int x)
                                 {
                                     var y = + +x;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int x)
                                    {
                                        var y = + +x;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the space between an address-of operator and an address-of operand is kept so the tokens do not glue into the logical-and operator
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-007")]
    public void NestedAddressOfKeepsSpace()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 unsafe void M(int x)
                                 {
                                     int** pp = & &x;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    unsafe void M(int x)
                                    {
                                        int** pp = & &x;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Characterizes today's deliberate policy for a block comment sharing the same line as an opening
    /// generic bracket: the whitespace rule is computed from the token pair alone and does not exempt a
    /// trailing comment in the left token's own trailing trivia, so the space is collapsed and the comment
    /// ends up directly against the bracket, exactly as it would for any other zero-space token pair. RH6011's
    /// own code fix withholds for this shape instead (see <c>documentation/rules/RH6011.md</c>), which is a
    /// deliberate, documented divergence rather than a defect in either surface. The bracket belongs to the type of an object
    /// creation: inside a declaration's type, the comment is refused (FMT-UNSUP-024)
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-005")]
    [Requirement("FMT-SPACE-013")]
    public void BlockCommentBeforeGenericBracketOnSameLineIsGluedToBracket()
    {
        // Arrange
        const string input = """
                             using System.Collections.Generic;

                             class C
                             {
                                 object M()
                                 {
                                     return new List /* Keep. */ <int>();
                                 }
                             }
                             """;
        const string expected = """
                                using System.Collections.Generic;

                                class C
                                {
                                    object M()
                                    {
                                        return new List /* Keep. */<int>();
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Characterizes today's deliberate policy for a block comment on the line above a continuation-line
    /// opening generic bracket: <see cref="Reihitsu.Formatter.Pipeline.HorizontalSpacing.HorizontalSpacingPhase"/>
    /// leaves the space before the bracket untouched, because the two tokens are not on the same line (see
    /// <c>documentation/rules/RH6011.md</c>), unlike the same-line shape in
    /// <see cref="BlockCommentBeforeGenericBracketOnSameLineIsGluedToBracket"/>. The column of the continuation
    /// line, one level deeper than the line of the statement it continues, is the indentation phase's decision, not one this
    /// rule owns. The bracket belongs to the type of an object creation: inside a declaration's type, the comment is refused
    /// (FMT-UNSUP-024)
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-001")]
    public void BlockCommentBeforeGenericBracketOnContinuationLineKeepsGapUntouched()
    {
        // Arrange
        const string input = """
                             using System.Collections.Generic;

                             class C
                             {
                                 object M()
                                 {
                                     return new List
                                         /* Keep. */ <int>();
                                 }
                             }
                             """;
        const string expected = """
                                using System.Collections.Generic;

                                class C
                                {
                                    object M()
                                    {
                                        return new List
                                            /* Keep. */ <int>();
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    #endregion // Methods
}