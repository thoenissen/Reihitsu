using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.Indentation;

/// <summary>
/// A line inside a wrapped argument-like list that a comment or directive keeps from being joined - a leading separator, or a
/// line inside an argument that starts at a token other than the argument's first token - is aligned with the list instead
/// of the enclosing statement's block column
/// </summary>
[TestClass]
public class ArgumentContinuationLineAlignmentTests : FormatterTestsBase
{
    #region Methods

    /// <summary>
    /// Verifies that a comma that starts a line of a tuple expression joins the element in front of it, like every token of a tuple
    /// that can stand on one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-100")]
    public void TupleLeadingCommaIsJoined()
    {
        // Arrange
        const string input = """
                             namespace Demo;

                             internal class Example
                             {
                                 internal void M()
                                 {
                                     var pair = (1
                                                 , 2);
                                 }
                             }
                             """;

        const string expected = """
                                namespace Demo;

                                internal class Example
                                {
                                    internal void M()
                                    {
                                        var pair = (1, 2);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a line inside a tuple element that a line comment holds is aligned with the element's first token, and that
    /// the element behind it starts a line of its own under the first one
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-100")]
    [Requirement("FMT-INDENT-013")]
    public void TupleElementInteriorLineHeldByLineCommentIsAlignedWithTheElement()
    {
        // Arrange
        const string input = """
                             namespace Demo;

                             internal class Example
                             {
                                 internal void M()
                                 {
                                     var pair = (( // keep
                                     1), 2);
                                 }
                             }
                             """;

        const string expected = """
                                namespace Demo;

                                internal class Example
                                {
                                    internal void M()
                                    {
                                        var pair = (( // keep
                                                    1),
                                                    2);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a line inside an argument that a line comment holds is aligned with the argument's first token
    /// </summary>
    [TestMethod]
    [Requirement("FMT-INDENT-013")]
    public void ArgumentInteriorLineHeldByLineCommentIsAlignedWithTheArgument()
    {
        // Arrange
        const string input = """
                             namespace Demo;

                             internal class Example
                             {
                                 internal void M()
                                 {
                                     N(out // keep
                                     var value);
                                 }
                             }
                             """;

        const string expected = """
                                namespace Demo;

                                internal class Example
                                {
                                    internal void M()
                                    {
                                        N(out // keep
                                          var value);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a held line inside a wrapped second argument is aligned with that argument's first token
    /// </summary>
    [TestMethod]
    [Requirement("FMT-INDENT-013")]
    public void ArgumentInteriorLineOfWrappedSecondArgumentIsAlignedWithThatArgument()
    {
        // Arrange
        const string input = """
                             namespace Demo;

                             internal class Example
                             {
                                 internal void M()
                                 {
                                     N(1,
                                       out // keep
                                     var value);
                                 }
                             }
                             """;

        const string expected = """
                                namespace Demo;

                                internal class Example
                                {
                                    internal void M()
                                    {
                                        N(1,
                                          out // keep
                                          var value);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an argument which starts a line is still aligned with the column after the opening parenthesis
    /// </summary>
    [TestMethod]
    public void WrappedArgumentStartStaysAlignedWithTheOpenParenthesis()
    {
        // Arrange
        const string input = """
                             namespace Demo;

                             internal class Example
                             {
                                 internal void M()
                                 {
                                     N(1,
                                       out var value);
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that a held line inside an element access argument is aligned with the argument's first token
    /// </summary>
    [TestMethod]
    [Requirement("FMT-INDENT-013")]
    public void ElementAccessInteriorLineHeldByLineCommentIsAlignedWithTheArgument()
    {
        // Arrange
        const string input = """
                             namespace Demo;

                             internal class Example
                             {
                                 internal void M()
                                 {
                                     var value = values[( // keep
                                     1)];
                                 }
                             }
                             """;

        const string expected = """
                                namespace Demo;

                                internal class Example
                                {
                                    internal void M()
                                    {
                                        var value = values[( // keep
                                                           1)];
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a named attribute value that a line comment keeps on its own line is aligned under the argument name
    /// </summary>
    [TestMethod]
    [Requirement("FMT-INDENT-013")]
    public void MemberAttributeNamedValueHeldByLineCommentIsAlignedUnderTheName()
    {
        // Arrange
        const string input = """
                             using System;

                             namespace Demo;

                             internal class Example
                             {
                                 [Obsolete(message: // keep
                                 "x")]
                                 internal void M()
                                 {
                                 }
                             }
                             """;

        const string expected = """
                                using System;

                                namespace Demo;

                                internal class Example
                                {
                                    [Obsolete(message: // keep
                                              "x")]
                                    internal void M()
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a named attribute value of a parameter attribute that a line comment keeps on its own line is aligned under the argument name
    /// </summary>
    [TestMethod]
    public void ParameterAttributeNamedValueHeldByLineCommentIsAlignedUnderTheName()
    {
        // Arrange
        const string input = """
                             using System;

                             namespace Demo;

                             internal class Example
                             {
                                 internal void M([Obsolete(message: // keep
                                 "x")] int value)
                                 {
                                 }
                             }
                             """;

        const string expected = """
                                using System;

                                namespace Demo;

                                internal class Example
                                {
                                    internal void M([Obsolete(message: // keep
                                                              "x")] int value)
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a line inside a type argument of an object creation that a line comment holds is aligned with the type
    /// argument's first token
    /// </summary>
    [TestMethod]
    [Requirement("FMT-INDENT-013")]
    public void TypeArgumentInteriorLineHeldByLineCommentIsAlignedWithTheTypeArgument()
    {
        // Arrange
        const string input = """
                             namespace Demo;

                             internal class Example
                             {
                                 private object Values => new System.Collections.Generic.List<System.Collections.Generic.List< // keep
                                 int>>();
                             }
                             """;

        const string expected = """
                                namespace Demo;

                                internal class Example
                                {
                                    private object Values => new System.Collections.Generic.List<System.Collections.Generic.List< // keep
                                                                                                 int>>();
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the clauses of a query argument are aligned with the query's first token rather than the argument name
    /// </summary>
    [TestMethod]
    [Requirement("FMT-INDENT-013")]
    public void QueryClausesOfNamedArgumentAreAlignedWithTheQueryStart()
    {
        // Arrange
        const string input = """
                             namespace Demo;

                             internal class Example
                             {
                                 internal void M()
                                 {
                                     N(o: from value in values
                                     where value > 0
                                     select value);
                                 }
                             }
                             """;

        const string expected = """
                                namespace Demo;

                                internal class Example
                                {
                                    internal void M()
                                    {
                                        N(o: from value in values
                                             where value > 0
                                             select value);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a line held by a comment behind a parenthesis inside a switch expression arm of an argument is not aligned
    /// with the argument but left to the switch expression, which places it exactly as it does outside an argument: one level
    /// deeper than the line of the arm it continues
    /// </summary>
    [TestMethod]
    [Requirement("FMT-INDENT-013")]
    [Requirement("FMT-INDENT-034")]
    public void HeldLineInsideSwitchExpressionArgumentIsLeftToTheSwitchExpression()
    {
        // Arrange
        const string input = """
                             namespace Demo;

                             internal class Example
                             {
                                 internal void M()
                                 {
                                     N(1,
                                       value switch
                                       {
                                           1 => ( // keep
                                               "one"),
                                           _ => "other",
                                       });
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that a line held by a comment behind a parenthesis inside an object initializer member of an argument is not
    /// aligned with the argument but left to the initializer, which places it exactly as it does outside an argument: one level
    /// deeper than the line of the member it continues
    /// </summary>
    [TestMethod]
    [Requirement("FMT-INDENT-013")]
    [Requirement("FMT-INDENT-034")]
    public void HeldLineInsideObjectInitializerArgumentIsLeftToTheInitializer()
    {
        // Arrange
        const string input = """
                             namespace Demo;

                             internal class Example
                             {
                                 internal void M()
                                 {
                                     N(new Example
                                       {
                                           A = ( // keep
                                               value),
                                       });
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that the clauses after an <c>into</c> continuation of a query argument are aligned with the query's first token
    /// like the clauses before it
    /// </summary>
    [TestMethod]
    public void QueryContinuationClausesOfPositionalArgumentAreAlignedWithTheQueryStart()
    {
        // Arrange
        const string input = """
                             namespace Demo;

                             internal class Example
                             {
                                 internal void M()
                                 {
                                     N(from value in values
                                     where value > 0
                                     select value into positive
                                     where positive > 1
                                     select positive);
                                 }
                             }
                             """;

        const string expected = """
                                namespace Demo;

                                internal class Example
                                {
                                    internal void M()
                                    {
                                        N(from value in values
                                          where value > 0
                                          select value into positive
                                          where positive > 1
                                          select positive);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the clauses after an <c>into</c> continuation of a named query argument are aligned with the query's first
    /// token rather than the argument name
    /// </summary>
    [TestMethod]
    public void QueryContinuationClausesOfNamedArgumentAreAlignedWithTheQueryStart()
    {
        // Arrange
        const string input = """
                             namespace Demo;

                             internal class Example
                             {
                                 internal void M()
                                 {
                                     N(o: from value in values
                                     select value into positive
                                     where positive > 1
                                     select positive);
                                 }
                             }
                             """;

        const string expected = """
                                namespace Demo;

                                internal class Example
                                {
                                    internal void M()
                                    {
                                        N(o: from value in values
                                             select value into positive
                                             where positive > 1
                                             select positive);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the clauses after a <c>group ... into</c> continuation of a query argument are aligned with the query's first
    /// token
    /// </summary>
    [TestMethod]
    public void GroupIntoContinuationClausesOfArgumentAreAlignedWithTheQueryStart()
    {
        // Arrange
        const string input = """
                             namespace Demo;

                             internal class Example
                             {
                                 internal void M()
                                 {
                                     N(from value in values
                                     group value by value into grouped
                                     select grouped.Key);
                                 }
                             }
                             """;

        const string expected = """
                                namespace Demo;

                                internal class Example
                                {
                                    internal void M()
                                    {
                                        N(from value in values
                                          group value by value into grouped
                                          select grouped.Key);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example of a line a comment keeps in front of an opening delimiter: the parenthesis of
    /// <c>checked</c> aligns with the element, the brace of an anonymous object with its <c>new</c>
    /// </summary>
    [TestMethod]
    [Requirement("FMT-INDENT-013")]
    public void SpecExampleKeptLineInFrontOfAnOpeningDelimiterIsPlacedByTheElementOrItsConstruct()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(object o, long a)
                                 {
                                     Use(o ?? (object)checked // c
                                     ((int)a));
                                     Use(o ?? new // c
                                     {
                                         A = 1
                                     });
                                 }

                                 void Use(object value)
                                 {
                                 }
                             }
                             """;

        const string expected = """
                                class C
                                {
                                    void M(object o, long a)
                                    {
                                        Use(o ?? (object)checked // c
                                            ((int)a));
                                        Use(o ?? new // c
                                                 {
                                                     A = 1
                                                 });
                                    }

                                    void Use(object value)
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    #endregion // Methods
}