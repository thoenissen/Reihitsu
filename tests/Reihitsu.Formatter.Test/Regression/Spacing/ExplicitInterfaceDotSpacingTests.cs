using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.Spacing;

/// <summary>
/// Full-pipeline tests for the dot of an explicit interface specifier: no whitespace on either side, for every kind of member that
/// implements an interface member explicitly, as for the dot of a member access
/// </summary>
[TestClass]
public class ExplicitInterfaceDotSpacingTests : FormatterTestsBase
{
    #region Tests

    /// <summary>
    /// Verifies the specification example: the dot between the interface's name and the member's name loses the whitespace on
    /// both sides and on one side
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-006")]
    public void SpecExampleExplicitInterfaceDotIsTight()
    {
        // Arrange
        const string input = """
                             interface I
                             {
                                 void M();

                                 int P { get; }
                             }

                             class C : I
                             {
                                 void I . M()
                                 {
                                 }

                                 int I .P => 1;
                             }
                             """;
        const string expected = """
                                interface I
                                {
                                    void M();

                                    int P { get; }
                                }

                                class C : I
                                {
                                    void I.M()
                                    {
                                    }

                                    int I.P => 1;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the members the specification example does not show: an indexer, an event, an operator, and a conversion
    /// operator of a generic interface, behind its <c>&gt;</c>, and a method of an interface with a qualified name each lose the
    /// whitespace around the dot
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-006")]
    public void ExplicitInterfaceDotOfEveryMemberKindIsTight()
    {
        // Arrange
        const string input = """
                             using System;

                             namespace N
                             {
                                 interface J
                                 {
                                     void M();
                                 }
                             }

                             interface I<T>
                                 where T : I<T>
                             {
                                 int this[int i] { get; }

                                 event EventHandler E;

                                 static abstract T operator +(T a, T b);

                                 static abstract implicit operator int(T t);
                             }

                             class C : I<C>, N.J
                             {
                                 int I<C> . this[int i] => i;

                                 event EventHandler I<C> . E
                                 {
                                     add
                                     {
                                     }

                                     remove
                                     {
                                     }
                                 }

                                 static C I<C> . operator +(C a, C b)
                                 {
                                     return a;
                                 }

                                 static implicit I<C> .operator int(C c)
                                 {
                                     return 0;
                                 }

                                 void N.J. M()
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                namespace N
                                {
                                    interface J
                                    {
                                        void M();
                                    }
                                }

                                interface I<T>
                                    where T : I<T>
                                {
                                    int this[int i] { get; }

                                    event EventHandler E;

                                    static abstract T operator +(T a, T b);

                                    static abstract implicit operator int(T t);
                                }

                                class C : I<C>, N.J
                                {
                                    int I<C>.this[int i] => i;

                                    event EventHandler I<C>.E
                                    {
                                        add
                                        {
                                        }

                                        remove
                                        {
                                        }
                                    }

                                    static C I<C>.operator +(C a, C b)
                                    {
                                        return a;
                                    }

                                    static implicit I<C>.operator int(C c)
                                    {
                                        return 0;
                                    }

                                    void N.J.M()
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    #endregion // Tests
}