using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.LineBreaks;

/// <summary>
/// A line that starts inside an element of an argument-, parameter-, attribute-, tuple- or type-argument-like list at a token
/// other than the element's first token is joined onto the previous line, unless a comment, a directive, disabled text,
/// or a construct that owns that line break keeps it
/// </summary>
[TestClass]
public class ListElementInteriorJoinTests : FormatterTestsBase
{
    #region Methods

    /// <summary>
    /// Verifies that an argument wrapped after its <c>out</c> modifier is joined onto one line with a separating space
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-015")]
    public void OutModifierWrappedBeforeDeclarationIsJoined()
    {
        // Arrange
        const string input = """
                             namespace Demo;

                             internal class Example
                             {
                                 internal void M()
                                 {
                                     N(out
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
                                        N(out var value);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a named argument whose value was wrapped after the colon is joined, so the argument list is no longer split
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-015")]
    public void NamedArgumentValueWrappedAfterColonIsJoinedAndTheListStaysOnOneLine()
    {
        // Arrange
        const string input = """
                             namespace Demo;

                             internal class Example
                             {
                                 internal void M()
                                 {
                                     N(first:
                                     1, 2);
                                 }
                             }
                             """;

        const string expected = """
                                namespace Demo;

                                internal class Example
                                {
                                    internal void M()
                                    {
                                        N(first: 1, 2);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a lambda argument whose expression body was wrapped after the arrow is joined onto the lambda's line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-041")]
    public void LambdaExpressionBodyWrappedAfterArrowIsJoined()
    {
        // Arrange
        const string input = """
                             namespace Demo;

                             internal class Example
                             {
                                 internal void M()
                                 {
                                     return values.Any(static value =>
                                     value > 0);
                                 }
                             }
                             """;

        const string expected = """
                                namespace Demo;

                                internal class Example
                                {
                                    internal void M()
                                    {
                                        return values.Any(static value => value > 0);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an argument wrapped after <c>await</c> is joined without merging the keyword into its operand
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-041")]
    public void AwaitWrappedBeforeOperandIsJoinedWithSeparatingSpace()
    {
        // Arrange
        const string input = """
                             namespace Demo;

                             internal class Example
                             {
                                 internal void M()
                                 {
                                     N(await
                                     GetAsync());
                                 }
                             }
                             """;

        const string expected = """
                                namespace Demo;

                                internal class Example
                                {
                                    internal void M()
                                    {
                                        N(await GetAsync());
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an object creation argument wrapped after <c>new</c> is joined
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-041")]
    public void NewWrappedBeforeTypeIsJoined()
    {
        // Arrange
        const string input = """
                             namespace Demo;

                             internal class Example
                             {
                                 internal void M()
                                 {
                                     Use(new
                                     Example());
                                 }
                             }
                             """;

        const string expected = """
                                namespace Demo;

                                internal class Example
                                {
                                    internal void M()
                                    {
                                        Use(new Example());
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a nested invocation argument wrapped before its opening parenthesis is joined without a space
    /// </summary>
    [TestMethod]
    public void InvocationWrappedBeforeOpenParenthesisIsJoinedWithoutSpace()
    {
        // Arrange
        const string input = """
                             namespace Demo;

                             internal class Example
                             {
                                 internal void M()
                                 {
                                     N(Create
                                     (1), 2);
                                 }
                             }
                             """;

        const string expected = """
                                namespace Demo;

                                internal class Example
                                {
                                    internal void M()
                                    {
                                        N(Create(1), 2);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a <c>typeof</c> argument wrapped before its opening parenthesis is joined without a space
    /// </summary>
    [TestMethod]
    public void TypeofWrappedBeforeOpenParenthesisIsJoinedWithoutSpace()
    {
        // Arrange
        const string input = """
                             namespace Demo;

                             internal class Example
                             {
                                 internal void M()
                                 {
                                     Use(typeof
                                     (int));
                                 }
                             }
                             """;

        const string expected = """
                                namespace Demo;

                                internal class Example
                                {
                                    internal void M()
                                    {
                                        Use(typeof(int));
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an index-from-end argument of an element access wrapped after the hat operator is joined
    /// </summary>
    [TestMethod]
    public void IndexFromEndOperandWrappedInElementAccessIsJoined()
    {
        // Arrange
        const string input = """
                             namespace Demo;

                             internal class Example
                             {
                                 internal void M()
                                 {
                                     var last = values[^
                                     1];
                                 }
                             }
                             """;

        const string expected = """
                                namespace Demo;

                                internal class Example
                                {
                                    internal void M()
                                    {
                                        var last = values[^1];
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that joining a negated negation keeps the two minus operators apart, so the token stream is unchanged
    /// </summary>
    [TestMethod]
    public void PrefixUnaryOperatorsAreNotMergedByTheJoin()
    {
        // Arrange
        const string input = """
                             namespace Demo;

                             internal class Example
                             {
                                 internal void M()
                                 {
                                     N(-
                                     -value);
                                 }
                             }
                             """;

        const string expected = """
                                namespace Demo;

                                internal class Example
                                {
                                    internal void M()
                                    {
                                        N(- -value);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a named tuple element whose value was wrapped after the colon is joined
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-015")]
    public void TupleExpressionNamedElementValueWrappedAfterColonIsJoined()
    {
        // Arrange
        const string input = """
                             namespace Demo;

                             internal class Example
                             {
                                 internal void M()
                                 {
                                     var pair = (A:
                                     1, B: 2);
                                 }
                             }
                             """;

        const string expected = """
                                namespace Demo;

                                internal class Example
                                {
                                    internal void M()
                                    {
                                        var pair = (A: 1, B: 2);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an argument wrapped across blank lines only is joined
    /// </summary>
    [TestMethod]
    public void BlankLinesInsideAnArgumentAreJoined()
    {
        // Arrange
        const string input = """
                             namespace Demo;

                             internal class Example
                             {
                                 internal void M()
                                 {
                                     N(out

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
                                        N(out var value);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a collection expression argument wrapped before its opening bracket is joined after the argument name
    /// </summary>
    [TestMethod]
    public void CollectionExpressionOpeningBracketWrappedAfterNamedArgumentColonIsJoined()
    {
        // Arrange
        const string input = """
                             namespace Demo;

                             internal class Example
                             {
                                 internal void M()
                                 {
                                     UseList(values:
                                     [1, 2]);
                                 }
                             }
                             """;

        const string expected = """
                                namespace Demo;

                                internal class Example
                                {
                                    internal void M()
                                    {
                                        UseList(values: [1, 2]);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a qualified type argument wrapped after its dot is joined
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-015")]
    public void QualifiedTypeArgumentWrappedAfterDotIsJoined()
    {
        // Arrange
        const string input = """
                             namespace Demo;

                             internal class Example
                             {
                                 private System.Collections.Generic.List<System.
                                 Int32> _values;
                             }
                             """;

        const string expected = """
                                namespace Demo;

                                internal class Example
                                {
                                    private System.Collections.Generic.List<System.Int32> _values;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the value of a named attribute argument of a parameter attribute is pulled up onto the argument name's line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-015")]
    public void NamedAttributeArgumentValueWrappedAfterColonIsJoined()
    {
        // Arrange
        const string input = """
                             using System;

                             namespace Demo;

                             internal class Example
                             {
                                 internal void M([Obsolete(message:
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
                                    internal void M([Obsolete(message: "x")] int value)
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the value of a named attribute property wrapped after the equals sign is joined while the wrap between the arguments stays
    /// </summary>
    [TestMethod]
    public void NamedAttributeArgumentValueWrappedAfterEqualsIsJoined()
    {
        // Arrange
        const string input = """
                             using System;

                             namespace Demo;

                             internal class Example
                             {
                                 [AttributeUsage(AttributeTargets.All,
                                                 AllowMultiple =
                                 true)]
                                 internal sealed class MarkerAttribute : Attribute;
                             }
                             """;

        const string expected = """
                                using System;

                                namespace Demo;

                                internal class Example
                                {
                                    [AttributeUsage(AttributeTargets.All,
                                                    AllowMultiple = true)]
                                    internal sealed class MarkerAttribute : Attribute;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an attribute of a parameter wrapped before its argument list is joined without a space
    /// </summary>
    [TestMethod]
    public void AttributeWrappedBeforeItsArgumentListIsJoined()
    {
        // Arrange
        const string input = """
                             using System;

                             namespace Demo;

                             internal class Example
                             {
                                 internal void M([Obsolete
                                 ("x")] int value)
                                 {
                                 }
                             }
                             """;

        const string expected = """
                                using System;

                                namespace Demo;

                                internal class Example
                                {
                                    internal void M([Obsolete("x")] int value)
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a parameter wrapped after its <c>ref</c> modifier is joined
    /// </summary>
    [TestMethod]
    public void ParameterWrappedAfterRefModifierIsJoined()
    {
        // Arrange
        const string input = """
                             namespace Demo;

                             internal class Example
                             {
                                 internal void M(ref
                                 int value)
                                 {
                                 }
                             }
                             """;

        const string expected = """
                                namespace Demo;

                                internal class Example
                                {
                                    internal void M(ref int value)
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a parameter wrapped between its type and its name is joined
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-015")]
    public void ParameterWrappedBetweenTypeAndNameIsJoined()
    {
        // Arrange
        const string input = """
                             namespace Demo;

                             internal class Example
                             {
                                 internal void M(int
                                 value)
                                 {
                                 }
                             }
                             """;

        const string expected = """
                                namespace Demo;

                                internal class Example
                                {
                                    internal void M(int value)
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a parameter whose default value was wrapped before the equals sign is joined
    /// </summary>
    [TestMethod]
    public void ParameterDefaultValueWrappedBeforeEqualsIsJoined()
    {
        // Arrange
        const string input = """
                             namespace Demo;

                             internal class Example
                             {
                                 internal void M(int value
                                 = 0)
                                 {
                                 }
                             }
                             """;

        const string expected = """
                                namespace Demo;

                                internal class Example
                                {
                                    internal void M(int value = 0)
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a nullable parameter type wrapped before its question mark is joined without a space
    /// </summary>
    [TestMethod]
    public void NullableParameterTypeWrappedBeforeQuestionMarkIsJoined()
    {
        // Arrange
        const string input = """
                             namespace Demo;

                             internal class Example
                             {
                                 internal void M(int
                                 ? value)
                                 {
                                 }
                             }
                             """;

        const string expected = """
                                namespace Demo;

                                internal class Example
                                {
                                    internal void M(int? value)
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an indexer parameter wrapped between its type and its name is joined
    /// </summary>
    [TestMethod]
    public void IndexerParameterWrappedBetweenTypeAndNameIsJoined()
    {
        // Arrange
        const string input = """
                             namespace Demo;

                             internal class Example
                             {
                                 internal int this[int
                                 index] => index;
                             }
                             """;

        const string expected = """
                                namespace Demo;

                                internal class Example
                                {
                                    internal int this[int index] => index;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a type parameter wrapped after its variance keyword is joined
    /// </summary>
    [TestMethod]
    public void TypeParameterWrappedAfterVarianceIsJoined()
    {
        // Arrange
        const string input = """
                             namespace Demo;

                             internal interface IExample<in
                             T>;
                             """;

        const string expected = """
                                namespace Demo;

                                internal interface IExample<in T>;
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a function pointer parameter wrapped after its <c>ref</c> modifier is joined
    /// </summary>
    [TestMethod]
    public void FunctionPointerParameterWrappedAfterRefModifierIsJoined()
    {
        // Arrange
        const string input = """
                             namespace Demo;

                             internal class Example
                             {
                                 internal unsafe void M(delegate*<ref
                                 int, void> callback)
                                 {
                                 }
                             }
                             """;

        const string expected = """
                                namespace Demo;

                                internal class Example
                                {
                                    internal unsafe void M(delegate*<ref int, void> callback)
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a local function parameter wrapped after its <c>in</c> modifier is joined
    /// </summary>
    [TestMethod]
    public void LocalFunctionParameterWrappedAfterModifierIsJoined()
    {
        // Arrange
        const string input = """
                             namespace Demo;

                             internal class Example
                             {
                                 internal void M()
                                 {
                                     int Local(in
                                     int value)
                                     {
                                         return value;
                                     }
                                 }
                             }
                             """;

        const string expected = """
                                namespace Demo;

                                internal class Example
                                {
                                    internal void M()
                                    {
                                        int Local(in int value)
                                        {
                                            return value;
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a tuple type element wrapped between its type and its name is joined
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-015")]
    public void TupleTypeElementWrappedBetweenTypeAndNameIsJoined()
    {
        // Arrange
        const string input = """
                             namespace Demo;

                             internal class Example
                             {
                                 private (int
                                 First, int Second) _pair;
                             }
                             """;

        const string expected = """
                                namespace Demo;

                                internal class Example
                                {
                                    private (int First, int Second) _pair;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a wrap between two arguments is not an interior wrap and stays
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-015")]
    public void WrapBetweenArgumentsIsNotJoined()
    {
        // Arrange
        const string input = """
                             namespace Demo;

                             internal class Example
                             {
                                 internal void M()
                                 {
                                     N(1,
                                       2);
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that a binary operator wrap inside an argument stays, because operator wraps keep their own layout
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-015")]
    public void BinaryOperatorWrapInsideArgumentIsNotJoined()
    {
        // Arrange
        const string input = """
                             namespace Demo;

                             internal class Example
                             {
                                 internal void M()
                                 {
                                     N(first
                                       + second,
                                       1);
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that the block body of a lambda argument keeps its own lines
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-015")]
    public void BlockLambdaArgumentBodyIsNotJoined()
    {
        // Arrange
        const string input = """
                             namespace Demo;

                             internal class Example
                             {
                                 internal void M()
                                 {
                                     N(value =>
                                       {
                                           Use(value);
                                       });
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that a conditional operator wrap inside an argument stays
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-015")]
    public void ConditionalOperatorWrapInsideArgumentIsNotJoined()
    {
        // Arrange
        const string input = """
                             namespace Demo;

                             internal class Example
                             {
                                 internal void M()
                                 {
                                     N(flag
                                           ? 1
                                           : 2);
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that a wrap inside an interpolation hole of an argument is not joined
    /// </summary>
    [TestMethod]
    public void InterpolationHoleWrapIsNotJoined()
    {
        // Arrange
        const string input = """
                             namespace Demo;

                             internal class Example
                             {
                                 internal void M()
                                 {
                                     N($"{first
                                          + second}");
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that an object initializer brace of an argument keeps its own line while the creation itself is joined
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-015")]
    public void ObjectInitializerOfArgumentIsNotJoined()
    {
        // Arrange
        const string input = """
                             namespace Demo;

                             internal class Example
                             {
                                 internal void M()
                                 {
                                     Use(new
                                     Example
                                         {
                                             Value = 1,
                                         });
                                 }
                             }
                             """;

        const string expected = """
                                namespace Demo;

                                internal class Example
                                {
                                    internal void M()
                                    {
                                        Use(new Example
                                            {
                                                Value = 1,
                                            });
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an interior wrap a line comment holds is not joined and is aligned with the argument's first token
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-001")]
    [Requirement("FMT-BREAK-015")]
    public void InteriorWrapHeldByLineCommentIsAlignedInsteadOfJoined()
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
    /// Verifies that an interior wrap held by a block comment on its own line is not joined
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-001")]
    [Requirement("FMT-BREAK-015")]
    public void InteriorWrapHeldByOwnLineBlockCommentIsAlignedInsteadOfJoined()
    {
        // Arrange
        const string input = """
                             namespace Demo;

                             internal class Example
                             {
                                 internal void M()
                                 {
                                     N(out
                                     /* keep */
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
                                        N(out

                                          /* keep */
                                          var value);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a line comment behind a parameter's modifier, which kept the parameter's interior wrap, refuses the input as
    /// unsupported
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    public void ParameterInteriorWrapHeldByLineCommentBehindAModifierIsUnsupported()
    {
        // Arrange
        const string input = """
                             namespace Demo;

                             internal class Example
                             {
                                 internal void M(ref // keep
                                 int value)
                                 {
                                 }
                             }
                             """;

        // Act & Assert
        AssertUnsupportedFor(ModifierCommentReason, input, "// keep");
    }

    /// <summary>
    /// Verifies that a cast argument wrapped after the cast's closing parenthesis is joined without a space
    /// </summary>
    [TestMethod]
    public void CastOperandWrappedAfterClosingParenthesisIsJoinedWithoutSpace()
    {
        // Arrange
        const string input = """
                             namespace Demo;

                             internal class Example
                             {
                                 internal void M()
                                 {
                                     N((int)
                                     value);
                                 }
                             }
                             """;

        const string expected = """
                                namespace Demo;

                                internal class Example
                                {
                                    internal void M()
                                    {
                                        N((int)value);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a tuple argument wrapped after an argument name is joined with a space, unlike an argument list's parenthesis
    /// </summary>
    [TestMethod]
    public void TupleArgumentWrappedAfterNamedArgumentColonKeepsItsSpace()
    {
        // Arrange
        const string input = """
                             namespace Demo;

                             internal class Example
                             {
                                 internal void M()
                                 {
                                     N(pair:
                                     (1, 2));
                                 }
                             }
                             """;

        const string expected = """
                                namespace Demo;

                                internal class Example
                                {
                                    internal void M()
                                    {
                                        N(pair: (1, 2));
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a lambda argument wrapped between its modifier and its parameter list is joined with a space
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-041")]
    public void LambdaParameterListWrappedAfterStaticModifierKeepsItsSpace()
    {
        // Arrange
        const string input = """
                             namespace Demo;

                             internal class Example
                             {
                                 internal void M()
                                 {
                                     N(static
                                     (int value) => value);
                                 }
                             }
                             """;

        const string expected = """
                                namespace Demo;

                                internal class Example
                                {
                                    internal void M()
                                    {
                                        N(static (int value) => value);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the links of a method chain argument keep their own lines, because chain wraps keep their own layout
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-015")]
    public void MethodChainWrapInsideArgumentIsNotJoined()
    {
        // Arrange
        const string input = """
                             namespace Demo;

                             internal class Example
                             {
                                 internal void M()
                                 {
                                     N(text.Trim()
                                           .ToUpper()
                                           .ToLower());
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that a named argument whose value is a verbatim string spanning lines keeps its wrap
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-015")]
    public void MultiLineVerbatimStringArgumentIsNotJoined()
    {
        // Arrange
        const string input = """
                             namespace Demo;

                             internal class Example
                             {
                                 internal void M()
                                 {
                                     N(text:
                                       @"first
                                     second");
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that a named argument whose value is a single-line verbatim string is joined
    /// </summary>
    [TestMethod]
    public void SingleLineVerbatimStringArgumentIsJoined()
    {
        // Arrange
        const string input = """
                             namespace Demo;

                             internal class Example
                             {
                                 internal void M()
                                 {
                                     N(text:
                                     @"first");
                                 }
                             }
                             """;

        const string expected = """
                                namespace Demo;

                                internal class Example
                                {
                                    internal void M()
                                    {
                                        N(text: @"first");
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the clauses of a query expression argument keep their own lines
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-015")]
    public void QueryClauseWrapInsideArgumentIsNotJoined()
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
                                       select value);
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that a single-line interpolated string argument wrapped after the argument name is joined
    /// </summary>
    [TestMethod]
    public void InterpolatedStringArgumentWrappedAfterNameIsJoined()
    {
        // Arrange
        const string input = """
                             namespace Demo;

                             internal class Example
                             {
                                 internal void M()
                                 {
                                     N(text:
                                     $"{first}");
                                 }
                             }
                             """;

        const string expected = """
                                namespace Demo;

                                internal class Example
                                {
                                    internal void M()
                                    {
                                        N(text: $"{first}");
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a named argument wrapped between its name and the colon is joined without a space before the colon
    /// </summary>
    [TestMethod]
    public void ArgumentNameWrappedBeforeColonIsJoinedWithoutSpace()
    {
        // Arrange
        const string input = """
                             namespace Demo;

                             internal class Example
                             {
                                 internal void M()
                                 {
                                     N(first
                                     : 1, 2);
                                 }
                             }
                             """;

        const string expected = """
                                namespace Demo;

                                internal class Example
                                {
                                    internal void M()
                                    {
                                        N(first: 1, 2);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a range argument wrapped before its range operator is joined without spaces around the operator
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-015")]
    public void RangeWrappedBeforeRangeOperatorIsJoinedWithoutSpace()
    {
        // Arrange
        const string input = """
                             namespace Demo;

                             internal class Example
                             {
                                 internal void M()
                                 {
                                     var slice = values[start
                                     ..end];
                                 }
                             }
                             """;

        const string expected = """
                                namespace Demo;

                                internal class Example
                                {
                                    internal void M()
                                    {
                                        var slice = values[start..end];
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the other side of the range join: the gap behind a postfix operator is the postfix expression's operator wrap, so a
    /// range whose start ends in a postfix <c>++</c>, <c>--</c>, or null-forgiving <c>!</c> keeps its line break in front of the
    /// range operator
    /// </summary>
    /// <param name="element">The bracketed argument, with the line break behind the postfix operator</param>
    /// <param name="front">The text at the end of the line in front of the line break</param>
    /// <param name="behind">The text at the start of the line behind the line break</param>
    [TestMethod]
    [Requirement("FMT-BREAK-015")]
    [DataRow("values[start++\n        ..end]", "values[start++", "..end];", DisplayName = "Postfix increment in front of a range operator")]
    [DataRow("values[start--\n        ..]", "values[start--", "..];", DisplayName = "Postfix decrement in front of an open range")]
    [DataRow("values[index!\n        ..end]", "values[index!", "..end];", DisplayName = "Null-forgiving operator in front of a range operator")]
    public void RangeWrappedBehindAPostfixOperatorKeepsItsLineBreak(string element, string front, string behind)
    {
        var input = $"namespace Demo;\n\ninternal class Example\n{{\n    internal void M(int[] values, int start, int end, System.Index? index)\n    {{\n        var slice = {element};\n    }}\n}}";

        AssertLineBreakIsKept(input, front, behind);
    }

    /// <summary>
    /// Verifies that a range argument wrapped after its range operator is joined without a space
    /// </summary>
    [TestMethod]
    public void RangeWrappedAfterRangeOperatorIsJoinedWithoutSpace()
    {
        // Arrange
        const string input = """
                             namespace Demo;

                             internal class Example
                             {
                                 internal void M()
                                 {
                                     var slice = values[start..
                                     end];
                                 }
                             }
                             """;

        const string expected = """
                                namespace Demo;

                                internal class Example
                                {
                                    internal void M()
                                    {
                                        var slice = values[start..end];
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an index-from-end operand wrapped after an open range operator is joined without a space
    /// </summary>
    [TestMethod]
    public void IndexFromEndWrappedAfterOpenRangeIsJoinedWithoutSpace()
    {
        // Arrange
        const string input = """
                             namespace Demo;

                             internal class Example
                             {
                                 internal void M()
                                 {
                                     var tail = values[..
                                     ^1];
                                 }
                             }
                             """;

        const string expected = """
                                namespace Demo;

                                internal class Example
                                {
                                    internal void M()
                                    {
                                        var tail = values[..^1];
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a <c>global::</c> qualified argument wrapped before the scope operator is joined without a space
    /// </summary>
    [TestMethod]
    public void GlobalAliasWrappedBeforeScopeOperatorIsJoinedWithoutSpace()
    {
        // Arrange
        const string input = """
                             namespace Demo;

                             internal class Example
                             {
                                 internal void M()
                                 {
                                     N(global
                                     ::System.Math.Max(1, 2));
                                 }
                             }
                             """;

        const string expected = """
                                namespace Demo;

                                internal class Example
                                {
                                    internal void M()
                                    {
                                        N(global::System.Math.Max(1, 2));
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a function pointer parameter type wrapped before its asterisk and its calling convention list is joined without spaces
    /// </summary>
    [TestMethod]
    public void FunctionPointerTypeWrappedInsideItsSyntaxIsJoinedWithoutSpaces()
    {
        // Arrange
        const string input = """
                             namespace Demo;

                             internal class Example
                             {
                                 internal unsafe void M(delegate
                                 * unmanaged
                                 [Cdecl]<int, void> callback)
                                 {
                                 }
                             }
                             """;

        const string expected = """
                                namespace Demo;

                                internal class Example
                                {
                                    internal unsafe void M(delegate* unmanaged[Cdecl]<int, void> callback)
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a parameter attribute target wrapped before its colon is joined without a space before the colon
    /// </summary>
    [TestMethod]
    public void AttributeTargetWrappedBeforeColonIsJoinedWithoutSpace()
    {
        // Arrange
        const string input = """
                             using System;

                             namespace Demo;

                             internal class Example
                             {
                                 internal void M([param
                                 : Obsolete] int value)
                                 {
                                 }
                             }
                             """;

        const string expected = """
                                using System;

                                namespace Demo;

                                internal class Example
                                {
                                    internal void M([param: Obsolete] int value)
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an anonymous method argument wrapped before its parameter list is collapsed onto the delegate keyword without a space, as outside an argument
    /// </summary>
    [TestMethod]
    public void AnonymousMethodArgumentParameterListIsCollapsedOntoTheDelegateKeyword()
    {
        // Arrange
        const string input = """
                             namespace Demo;

                             internal class Example
                             {
                                 internal void M()
                                 {
                                     N(delegate
                                     (int x)
                                     {
                                         return x;
                                     });
                                 }
                             }
                             """;

        const string expected = """
                                namespace Demo;

                                internal class Example
                                {
                                    internal void M()
                                    {
                                        N(delegate(int x)
                                          {
                                              return x;
                                          });
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an interior wrap a pragma directive holds is not joined and is aligned with the argument's first token
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-001")]
    [Requirement("FMT-BREAK-015")]
    public void InteriorWrapHeldByPragmaDirectiveIsAlignedInsteadOfJoined()
    {
        // Arrange
        const string input = """
                             namespace Demo;

                             internal class Example
                             {
                                 internal void M()
                                 {
                                     N(out
                             #pragma warning disable CS0168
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
                                        N(out
                                #pragma warning disable CS0168
                                          var value);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that interior wraps held by conditional directives are not joined, the disabled text is untouched, and the active tokens are aligned with the argument's first token
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-001")]
    [Requirement("FMT-BREAK-015")]
    public void InteriorWrapHeldByConditionalDirectivesIsAlignedInsteadOfJoined()
    {
        // Arrange
        const string input = """
                             namespace Demo;

                             internal class Example
                             {
                                 internal void M()
                                 {
                                     N(out
                             #if NEVER
                                             int
                             #else
                                     var
                             #endif
                                     value);
                                 }
                             }
                             """;

        const string expected = """
                                namespace Demo;

                                internal class Example
                                {
                                    internal void M()
                                    {
                                        N(out
                                #if NEVER
                                                int
                                #else
                                          var
                                #endif
                                          value);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a parameter wrap that disabled text between the parameter's type and its name holds is not joined and is
    /// aligned with the parameter's first token; disabled text behind a parameter modifier is refused as unsupported
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-001")]
    [Requirement("FMT-BREAK-015")]
    public void ParameterInteriorWrapHeldByDisabledTextIsAlignedInsteadOfJoined()
    {
        // Arrange
        const string input = """
                             namespace Demo;

                             internal class Example
                             {
                                 internal void M(int
                             #if NEVER
                                     extra
                             #endif
                                 value)
                                 {
                                 }
                             }
                             """;

        const string expected = """
                                namespace Demo;

                                internal class Example
                                {
                                    internal void M(int
                                #if NEVER
                                        extra
                                #endif
                                                    value)
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a single-line interpolated string that starts the first element of a wrapped collection expression in an
    /// argument list is not joined onto the opening bracket: it starts the line after the bracket, as a plain string literal does
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-015")]
    [Requirement("FMT-BREAK-022")]
    public void InterpolatedStringStartingTheFirstElementOfACollectionExpressionInAnArgumentIsNotJoinedOntoTheBracket()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(object a, object b, int y)
                                 {
                                     M(null, [
                                         $"a{y}",
                                         "b"
                                     ], y);
                                     M(null, [
                                         "a",
                                         "b"
                                     ], y);
                                 }
                             }
                             """;

        const string expected = """
                                class C
                                {
                                    void M(object a, object b, int y)
                                    {
                                        M(null,
                                          [
                                              $"a{y}",
                                              "b"
                                          ],
                                          y);
                                        M(null,
                                          [
                                              "a",
                                              "b"
                                          ],
                                          y);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a single-line interpolated string that starts the first element of a collection initializer in an argument
    /// list is not joined onto the opening brace: it starts the line after the brace, as a plain string literal does
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-015")]
    [Requirement("FMT-BREAK-021")]
    public void InterpolatedStringStartingTheFirstElementOfACollectionInitializerInAnArgumentIsNotJoinedOntoTheBrace()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(object a, object b, int y)
                                 {
                                     M(null, new System.Collections.Generic.List<string>
                                     {
                                         $"a{y}",
                                         "b"
                                     }, y);
                                     M(null, new System.Collections.Generic.List<string>
                                     {
                                         "a",
                                         "b"
                                     }, y);
                                 }
                             }
                             """;

        const string expected = """
                                class C
                                {
                                    void M(object a, object b, int y)
                                    {
                                        M(null,
                                          new System.Collections.Generic.List<string>
                                          {
                                              $"a{y}",
                                              "b"
                                          },
                                          y);
                                        M(null,
                                          new System.Collections.Generic.List<string>
                                          {
                                              "a",
                                              "b"
                                          },
                                          y);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a single-line interpolated string that starts the first element of a wrapped complex element initializer in
    /// an argument list is not joined onto the element's opening brace: it starts the line after the brace, as a plain string
    /// literal does
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-015")]
    [Requirement("FMT-BREAK-022")]
    public void InterpolatedStringStartingTheFirstElementOfAComplexElementInitializerInAnArgumentIsNotJoinedOntoTheBrace()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(object a, object b, int y)
                                 {
                                     M(null, new System.Collections.Generic.Dictionary<string, string>
                                     {
                                         {
                                             $"a{y}",
                                             "b"
                                         }
                                     }, y);
                                     M(null, new System.Collections.Generic.Dictionary<string, string>
                                     {
                                         {
                                             "a",
                                             "b"
                                         }
                                     }, y);
                                 }
                             }
                             """;

        const string expected = """
                                class C
                                {
                                    void M(object a, object b, int y)
                                    {
                                        M(null,
                                          new System.Collections.Generic.Dictionary<string, string>
                                          {
                                              {
                                                  $"a{y}",
                                                  "b"
                                              }
                                          },
                                          y);
                                        M(null,
                                          new System.Collections.Generic.Dictionary<string, string>
                                          {
                                              {
                                                  "a",
                                                  "b"
                                              }
                                          },
                                          y);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    #endregion // Methods
}