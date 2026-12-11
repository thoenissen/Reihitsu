using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.LineBreaks;

/// <summary>
/// Full-pipeline tests for a wrapped type parameter list whose element holds an attribute argument with a member access split in
/// front of its dot (FMT-BREAK-014): the chain layout joins that line break, the element is judged as the phase leaves it, and the
/// list is joined in the first pass, while a comment or a directive that keeps the line break keeps the list wrapped
/// </summary>
[TestClass]
public class TypeParameterAttributeArgumentChainJoinTests : FormatterTestsBase
{
    #region Methods

    /// <summary>
    /// Verifies the example of FMT-BREAK-014 in which the chain join inside an attribute argument of a type parameter leaves the
    /// type parameter lists of a class and a method joined in the first pass, and a comment in front of the link keeps a list wrapped
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-014")]
    [Requirement("FMT-PIPE-004")]
    public void SpecExampleChainJoinInsideATypeParameterAttributeArgumentLeavesTheListJoined()
    {
        // Arrange
        const string input = """
                             using System;

                             class A : Attribute
                             {
                                 public A(int x)
                                 {
                                 }
                             }

                             class C<[A(int
                                 .MaxValue)] T,
                                 U>
                             {
                                 void M<[A(int
                                     .MaxValue)] V,
                                     W>()
                                 {
                                 }
                             }

                             class D<[A(int // c
                                 .MaxValue)] T,
                                 U>;
                             """;
        const string expected = """
                                using System;

                                class A : Attribute
                                {
                                    public A(int x)
                                    {
                                    }
                                }

                                class C<[A(int.MaxValue)] T, U>
                                {
                                    void M<[A(int.MaxValue)] V, W>()
                                    {
                                    }
                                }

                                class D<[A(int // c
                                           .MaxValue)] T,
                                        U>;
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a later type parameter whose attribute argument holds a member access split in front of its dot leaves the
    /// list joined in the first pass
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-014")]
    public void ChainJoinInsideTheAttributeArgumentOfALaterTypeParameterLeavesTheListJoined()
    {
        // Arrange
        const string input = """
                             using System;

                             class A : Attribute
                             {
                                 public A(int x)
                                 {
                                 }
                             }

                             class C<T,
                                 [A(int
                                 .MaxValue)] U>;
                             """;
        const string expected = """
                                using System;

                                class A : Attribute
                                {
                                    public A(int x)
                                    {
                                    }
                                }

                                class C<T, [A(int.MaxValue)] U>;
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a type parameter whose attribute list also ends its line and whose attribute argument holds a member access
    /// split in front of its dot leaves the list joined in the first pass
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-014")]
    public void ChainJoinInsideAnAttributeListEndingItsLineLeavesTheListJoined()
    {
        // Arrange
        const string input = """
                             using System;

                             class A : Attribute
                             {
                                 public A(int x)
                                 {
                                 }
                             }

                             class C
                             {
                                 void M<[A(int
                                     .MaxValue)]
                                     V,
                                     W>()
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                class A : Attribute
                                {
                                    public A(int x)
                                    {
                                    }
                                }

                                class C
                                {
                                    void M<[A(int.MaxValue)] V, W>()
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the type parameter lists of a delegate, a struct, an interface, a record, a record struct, and a local
    /// function are joined in the first pass when an attribute argument of their first element holds a member access split in
    /// front of its dot
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-014")]
    public void ChainJoinInsideATypeParameterAttributeArgumentLeavesEveryOwnersListJoined()
    {
        // Arrange
        const string input = """
                             using System;

                             class A : Attribute
                             {
                                 public A(int x)
                                 {
                                 }
                             }

                             delegate void D<[A(int
                                 .MaxValue)] T,
                                 U>();

                             struct S<[A(int
                                 .MaxValue)] T,
                                 U>;

                             interface I<[A(int
                                 .MaxValue)] T,
                                 U>;

                             record R<[A(int
                                 .MaxValue)] T,
                                 U>;

                             record struct Q<[A(int
                                 .MaxValue)] T,
                                 U>;

                             class L
                             {
                                 void M()
                                 {
                                     void F<[A(int
                                         .MaxValue)] T,
                                         U>()
                                     {
                                     }
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                class A : Attribute
                                {
                                    public A(int x)
                                    {
                                    }
                                }

                                delegate void D<[A(int.MaxValue)] T, U>();

                                struct S<[A(int.MaxValue)] T, U>;

                                interface I<[A(int.MaxValue)] T, U>;

                                record R<[A(int.MaxValue)] T, U>;

                                record struct Q<[A(int.MaxValue)] T, U>;

                                class L
                                {
                                    void M()
                                    {
                                        void F<[A(int.MaxValue)] T, U>()
                                        {
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a type parameter list whose only line break stands in front of the dot of a member access inside an attribute
    /// argument ends on one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-014")]
    public void ChainJoinInsideATypeParameterAttributeArgumentWithoutALineBreakBetweenElementsEndsOnOneLine()
    {
        // Arrange
        const string input = """
                             using System;

                             class A : Attribute
                             {
                                 public A(int x)
                                 {
                                 }
                             }

                             class C<[A(int
                                 .MaxValue)] T, U>;
                             """;
        const string expected = """
                                using System;

                                class A : Attribute
                                {
                                    public A(int x)
                                    {
                                    }
                                }

                                class C<[A(int.MaxValue)] T, U>;
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a pragma directive in front of the dot of a member access inside an attribute argument of a type parameter
    /// keeps that line break, which counts, so the type parameter list stays wrapped
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-001")]
    [Requirement("FMT-BREAK-014")]
    public void PragmaDirectiveInFrontOfALinkInsideATypeParameterAttributeArgumentKeepsTheListWrapped()
    {
        // Arrange
        const string input = """
                             using System;

                             class A : Attribute
                             {
                                 public A(int x)
                                 {
                                 }
                             }

                             class C<[A(int
                             #pragma warning disable CS0168
                                 .MaxValue)] T,
                                 U>;
                             """;
        const string expected = """
                                using System;

                                class A : Attribute
                                {
                                    public A(int x)
                                    {
                                    }
                                }

                                class C<[A(int
                                #pragma warning disable CS0168
                                           .MaxValue)] T,
                                        U>;
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a block comment ending the line in front of the dot of a member access inside an attribute argument of a type
    /// parameter keeps that line break, which counts, so the type parameter list stays wrapped
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-001")]
    [Requirement("FMT-BREAK-014")]
    public void BlockCommentInFrontOfALinkInsideATypeParameterAttributeArgumentKeepsTheListWrapped()
    {
        // Arrange
        const string input = """
                             using System;

                             class A : Attribute
                             {
                                 public A(int x)
                                 {
                                 }
                             }

                             class C<[A(int /* c */
                                 .MaxValue)] T,
                                 U>;
                             """;
        const string expected = """
                                using System;

                                class A : Attribute
                                {
                                    public A(int x)
                                    {
                                    }
                                }

                                class C<[A(int /* c */
                                           .MaxValue)] T,
                                        U>;
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    #endregion // Methods
}