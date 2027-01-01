using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.LineBreaks;

/// <summary>
/// Full-pipeline tests for the opening parenthesis of an attribute's argument list written on the line below the attribute's
/// name (FMT-BREAK-107)
/// </summary>
[TestClass]
public class AttributeArgumentListLineStartTests : FormatterTestsBase
{
    #region Methods

    /// <summary>
    /// Verifies the specification example: the argument list of an attribute of a type and of a parameter joins the line of the
    /// name, a blank line in the gap goes with the join, and so does an empty list
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-107")]
    public void SpecExampleArgumentListOfAnAttributeJoinsTheLineOfItsName()
    {
        const string input = """
                             using System;

                             [A
                                 (1)]
                             [A

                                 ()]
                             class C
                             {
                                 void M([A
                                            (1)] int a, int b)
                                 {
                                 }
                             }

                             [AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
                             class A : Attribute
                             {
                                 public A(params int[] values)
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                [A(1)]
                                [A()]
                                class C
                                {
                                    void M([A(1)] int a, int b)
                                    {
                                    }
                                }

                                [AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
                                class A : Attribute
                                {
                                    public A(params int[] values)
                                    {
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example: a comment in the gap refuses the input as a whole
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-107")]
    [Requirement("FMT-UNSUP-014")]
    public void SpecExampleCommentInTheGapIsUnsupported()
    {
        const string input = """
                             using System;

                             class C
                             {
                                 [Obsolete // old
                                     ("old")]
                                 void M()
                                 {
                                 }
                             }
                             """;

        AssertUnsupportedFor(AttachedPartCommentReason, input, "// old");
    }

    /// <summary>
    /// Verifies that the join does not depend on the declaration that owns the attribute or its target specifier
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-107")]
    public void ArgumentListJoinsWhateverDeclarationOwnsTheAttribute()
    {
        const string input = """
                             using System;

                             [assembly: A
                                 (1)]

                             [A
                                 (1)]
                             class C<[A
                                 (1)] T>
                             {
                                 [field: A
                                 (1)]
                                 private int _value;

                                 [A
                                 (1)]
                                 public int Value
                                 {
                                     [A
                                 (1)]
                                     get;
                                 }

                                 [return: A
                                 (1)]
                                 public int M([A
                                 (1)] int a)
                                 {
                                     return a;
                                 }
                             }

                             enum E
                             {
                                 [A
                                 (1)]
                                 X
                             }

                             [AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
                             class A : Attribute
                             {
                                 public A(params int[] values)
                                 {
                                 }
                             }

                             class G<T> : Attribute
                             {
                                 public G(int a)
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                [assembly: A(1)]

                                [A(1)]
                                class C<[A(1)] T>
                                {
                                    [field: A(1)]
                                    private int _value;

                                    [A(1)]
                                    public int Value
                                    {
                                        [A(1)]
                                        get;
                                    }

                                    [return: A(1)]
                                    public int M([A(1)] int a)
                                    {
                                        return a;
                                    }
                                }

                                enum E
                                {
                                    [A(1)]
                                    X
                                }

                                [AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
                                class A : Attribute
                                {
                                    public A(params int[] values)
                                    {
                                    }
                                }

                                class G<T> : Attribute
                                {
                                    public G(int a)
                                    {
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the argument list of an attribute of a lambda and of a local function joins, and that of a generic and a
    /// qualified name
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-107")]
    public void ArgumentListOfAnAttributeInsideAMethodAndBehindEveryFormOfNameJoins()
    {
        const string input = """
                             using System;

                             class C
                             {
                                 [G<int>
                                 (1)]
                                 [global::A
                                 (1)]
                                 public int M(int a)
                                 {
                                     Func<int, int> f = [A
                                 (1)] (x) => x;

                                     return L(f(a));

                                     [A
                                 (1)]
                                     static int L(int x)
                                     {
                                         return x;
                                     }
                                 }
                             }

                             [AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
                             class A : Attribute
                             {
                                 public A(params int[] values)
                                 {
                                 }
                             }

                             class G<T> : Attribute
                             {
                                 public G(int a)
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                class C
                                {
                                    [G<int>(1)]
                                    [global::A(1)]
                                    public int M(int a)
                                    {
                                        Func<int, int> f = [A(1)] (x) => x;

                                        return L(f(a));

                                        [A(1)]
                                        static int L(int x)
                                        {
                                            return x;
                                        }
                                    }
                                }

                                [AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
                                class A : Attribute
                                {
                                    public A(params int[] values)
                                    {
                                    }
                                }

                                class G<T> : Attribute
                                {
                                    public G(int a)
                                    {
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the arguments of a joined list are laid out from the column in which the parenthesis then stands, and that
    /// a list on one line stays there
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-107")]
    public void ArgumentsOfAJoinedListAreAlignedBehindItsParenthesis()
    {
        const string input = """
                             using System;

                             [A
                                 (1,
                                  2)]
                             [A
                                 (1, 2)]
                             class C
                             {
                                 public int A { get; }
                             }

                             [AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
                             class A : Attribute
                             {
                                 public A(params int[] values)
                                 {
                                 }
                             }

                             class G<T> : Attribute
                             {
                                 public G(int a)
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                [A(1,
                                   2)]
                                [A(1, 2)]
                                class C
                                {
                                    public int A { get; }
                                }

                                [AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
                                class A : Attribute
                                {
                                    public A(params int[] values)
                                    {
                                    }
                                }

                                class G<T> : Attribute
                                {
                                    public G(int a)
                                    {
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    #endregion // Methods
}