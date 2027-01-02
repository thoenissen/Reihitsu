using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.Spacing;

/// <summary>
/// Full-pipeline tests for the space between a modifier of a member or a local function and the <c>(</c> of a tuple type that
/// starts the declaration's type: one space, whatever the tuple type is built into and whether the author wrote the gap on one
/// line or the line-break phase joined it, while a tuple type further inside the type keeps its gap and the <c>ref</c> of a type is
/// not this rule's
/// </summary>
[TestClass]
public class ModifierTupleTypeSpacingTests : FormatterTestsBase
{
    #region Tests

    /// <summary>
    /// Verifies the specification example: the modifiers of a field, a property, a method, an operator, a local function, and a
    /// struct member get one space in front of a type that starts with a tuple type
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-038")]
    public void SpecExampleModifierInFrontOfATupleTypeGetsOneSpace()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 public(int, int) G;

                                 public(int, int)[] A;

                                 public(int, int)? O;

                                 public(int, int) P { get; set; }

                                 static(int A,int B)M()
                                 {
                                     return default;
                                 }

                                 public static(int, int) operator +(C a, C b)
                                 {
                                     return default;
                                 }

                                 void N()
                                 {
                                     static(int, int) K()
                                     {
                                         return default;
                                     }

                                     static(int, int)[] L()
                                     {
                                         return default!;
                                     }
                                 }
                             }

                             struct S
                             {
                                 public readonly(int, int) M()
                                 {
                                     return default;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    public (int, int) G;
                                    public (int, int)[] A;
                                    public (int, int)? O;

                                    public (int, int) P { get; set; }

                                    static (int A, int B) M()
                                    {
                                        return default;
                                    }

                                    public static (int, int) operator +(C a, C b)
                                    {
                                        return default;
                                    }

                                    void N()
                                    {
                                        static (int, int) K()
                                        {
                                            return default;
                                        }

                                        static (int, int)[] L()
                                        {
                                            return default!;
                                        }
                                    }
                                }

                                struct S
                                {
                                    public readonly (int, int) M()
                                    {
                                        return default;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the modifiers and declarations the specification example does not show: an indexer, a pointer type built on a
    /// tuple type, an extern method, a partial method, a required property, an abstract, a virtual, an override, and a sealed
    /// member each get one space, and a run of spaces becomes one
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-038")]
    public void EveryModifierInFrontOfATupleTypeGetsOneSpace()
    {
        // Arrange
        const string input = """
                             abstract partial class B
                             {
                                 public(int, int) this[int i] => default;

                                 unsafe(int, int)* _p;

                                 static extern(int, int) E();

                                 public partial(int, int) Q();

                                 public required(int, int) R { get; init; }

                                 protected abstract(int, int) T();

                                 protected virtual(int, int) V()
                                 {
                                     return default;
                                 }

                                 internal  (int, int) W;
                             }

                             class D : B
                             {
                                 protected sealed override(int, int) V()
                                 {
                                     return default;
                                 }

                                 protected override(int, int) T()
                                 {
                                     return default;
                                 }
                             }
                             """;
        const string expected = """
                                abstract partial class B
                                {
                                    public (int, int) this[int i] => default;

                                    unsafe (int, int)* _p;

                                    static extern (int, int) E();

                                    public partial (int, int) Q();

                                    public required (int, int) R { get; init; }

                                    protected abstract (int, int) T();

                                    protected virtual (int, int) V()
                                    {
                                        return default;
                                    }

                                    internal (int, int) W;
                                }

                                class D : B
                                {
                                    protected sealed override (int, int) V()
                                    {
                                        return default;
                                    }

                                    protected override (int, int) T()
                                    {
                                        return default;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the other side of the rule: a modifier in front of a word keeps its one space while the tuple type inside the
    /// type stays tight behind <c>&lt;</c>, the modifier in front of a <c>ref</c> or <c>ref readonly</c> type stands in front of a
    /// word while the <c>ref</c> and the <c>readonly</c> get their space from FMT-SPACE-024, and a delegate declaration's
    /// <c>delegate</c> keyword, which is no modifier, keeps its gap
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-038")]
    [Requirement("FMT-SPACE-024")]
    public void TupleTypeThatDoesNotStandBehindAModifierKeepsItsGap()
    {
        // Arrange
        const string input = """
                             using System.Collections.Generic;

                             class C
                             {
                                 static (int, int) s_t;

                                 public List<(int, int)> L;

                                 public ref(int, int) M()
                                 {
                                     return ref s_t;
                                 }

                                 public ref readonly(int, int) N()
                                 {
                                     return ref s_t;
                                 }

                                 public delegate(int, int) D();
                             }
                             """;
        const string expected = """
                                using System.Collections.Generic;

                                class C
                                {
                                    static (int, int) s_t;

                                    public List<(int, int)> L;

                                    public ref (int, int) M()
                                    {
                                        return ref s_t;
                                    }

                                    public ref readonly (int, int) N()
                                    {
                                        return ref s_t;
                                    }

                                    public delegate(int, int) D();
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the member modifier <c>new</c> in front of a tuple type, which gets its one space from the keyword rule that
    /// decides before this rule, with the same output
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-012")]
    public void MemberNewInFrontOfATupleTypeGetsOneSpace()
    {
        // Arrange
        const string input = """
                             class B
                             {
                                 public (int, int) G;
                             }

                             class D : B
                             {
                                 new(int, int) G;
                             }
                             """;
        const string expected = """
                                class B
                                {
                                    public (int, int) G;
                                }

                                class D : B
                                {
                                    new (int, int) G;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a gap behind a modifier that the line-break phase joins in front of a tuple type gets the space, as the same
    /// gap written on one line does
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-038")]
    [Requirement("FMT-BREAK-041")]
    public void JoinedModifierInFrontOfATupleTypeGetsOneSpace()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 public
                                     (int, int) G;

                                 static
                                     (int, int) F()
                                 {
                                     return default;
                                 }

                                 void N()
                                 {
                                     static
                                         (int, int)[] K()
                                     {
                                         return default!;
                                     }
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    public (int, int) G;

                                    static (int, int) F()
                                    {
                                        return default;
                                    }

                                    void N()
                                    {
                                        static (int, int)[] K()
                                        {
                                            return default!;
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    #endregion // Tests
}