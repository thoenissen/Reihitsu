using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.LineBreaks;

/// <summary>
/// Full-pipeline tests for the join of a name split at its <c>.</c> or <c>::</c> (FMT-BREAK-052): the line breaks on both sides of
/// the separator of a qualified name, an alias-qualified name, and an explicit interface specifier are removed wherever the name
/// stands, and the construct around the name is then laid out as when written on one line
/// </summary>
[TestClass]
public class NameSeparatorJoinTests : FormatterTestsBase
{
    #region Methods

    /// <summary>
    /// Verifies the specification example: every name joins on both sides of its separator, the using directives are ordered by
    /// their joined names, and the property's accessor list stands on its line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-052")]
    public void SpecExampleEveryNameIsJoined()
    {
        // Arrange
        const string input = """
                             using static System.
                                 Math;
                             using System
                                 .Text;
                             using X = global::
                                 System.IO;

                             namespace A.
                                 B
                             {
                                 class C : System.
                                     IDisposable
                                 {
                                     System.
                                         String P { get; set; }

                                     void System.IDisposable.
                                         Dispose()
                                     {
                                     }

                                     void M(object o)
                                     {
                                         var t = typeof(System.
                                             String);
                                         var n = new System.
                                             Text.StringBuilder();
                                         var c = (System
                                             .Int32)o;
                                         var d = default(global
                                             ::System.Int32);
                                         var e = o is System.
                                             String s;
                                     }
                                 }
                             }
                             """;
        const string expected = """
                                using System.Text;

                                using static System.Math;

                                using X = global::System.IO;

                                namespace A.B
                                {
                                    class C : System.IDisposable
                                    {
                                        System.String P { get; set; }

                                        void System.IDisposable.Dispose()
                                        {
                                        }

                                        void M(object o)
                                        {
                                            var t = typeof(System.String);
                                            var n = new System.Text.StringBuilder();
                                            var c = (System.Int32)o;
                                            var d = default(global::System.Int32);
                                            var e = o is System.String s;
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the name in the places of a statement the specification example does not show: each name joins on both sides of
    /// its separator
    /// </summary>
    /// <param name="statement">The statement with the line break inside the name</param>
    /// <param name="joined">The joined statement</param>
    [TestMethod]
    [Requirement("FMT-BREAK-052")]
    [DataRow("        System.\n            String s = \"\";", "        System.String s = \"\";", DisplayName = "Type of a local")]
    [DataRow("        var z = sizeof(System.\n            Int32);", "        var z = sizeof(System.Int32);", DisplayName = "Sizeof")]
    [DataRow("        var r = new System.\n            Int32[3];", "        var r = new System.Int32[3];", DisplayName = "Array creation")]
    [DataRow("        var l = new System.\n            Collections.\n            Generic.List<int>();", "        var l = new System.Collections.Generic.List<int>();", DisplayName = "Three separators")]
    [DataRow("        var g = default(global::\n            System.\n            Int32);", "        var g = default(global::System.Int32);", DisplayName = "Alias qualifier and a dot")]
    [DataRow("        var t = typeof(System.\n\n            String);", "        var t = typeof(System.String);", DisplayName = "Across a blank line")]
    [DataRow("        var t = typeof(System\n            .String);", "        var t = typeof(System.String);", DisplayName = "In front of the dot")]
    [DataRow("        var t = typeof(System\n            .\n            String);", "        var t = typeof(System.String);", DisplayName = "On both sides of the dot")]
    [DataRow("        Use(default(System.\n            String));", "        Use(default(System.String));", DisplayName = "Inside a list element")]
    public void NameIsJoinedWhereverItStands(string statement, string joined)
    {
        AssertRuleResult(WrapInMethod(statement), WrapInMethod(joined));
    }

    /// <summary>
    /// Verifies the names of declarations the specification example does not show: a file-scoped namespace, a return type, and
    /// the explicit interface specifier of a property, an indexer, an event, and a member of a generic interface, each joined
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-052")]
    public void NamesOfDeclarationsAreJoined()
    {
        // Arrange
        const string input = """
                             namespace A.
                                 B;

                             interface I
                             {
                                 int P { get; }

                                 int this[int i] { get; }

                                 event System.Action E;
                             }

                             interface J<T>
                             {
                                 void M();
                             }

                             class C : I, J<int>
                             {
                                 int I.
                                     P => 1;

                                 int I.
                                     this[int i] => i;

                                 event System.Action I.
                                     E
                                 {
                                     add
                                     {
                                     }
                                     remove
                                     {
                                     }
                                 }

                                 void J<int>
                                     .M()
                                 {
                                 }

                                 System.
                                     String Get()
                                 {
                                     return "";
                                 }
                             }
                             """;
        const string expected = """
                                namespace A.B;

                                interface I
                                {
                                    int P { get; }

                                    int this[int i] { get; }

                                    event System.Action E;
                                }

                                interface J<T>
                                {
                                    void M();
                                }

                                class C : I, J<int>
                                {
                                    int I.P => 1;

                                    int I.this[int i] => i;

                                    event System.Action I.E
                                    {
                                        add
                                        {
                                        }
                                        remove
                                        {
                                        }
                                    }

                                    void J<int>.M()
                                    {
                                    }

                                    System.String Get()
                                    {
                                        return "";
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the explicit interface specifier of an operator: the name joins on both sides of its separator
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-052")]
    public void ExplicitInterfaceSpecifierOfAnOperatorIsJoined()
    {
        // Arrange
        const string input = """
                             interface I<T>
                                 where T : I<T>
                             {
                                 static abstract T operator +(T a, T b);
                             }

                             class C : I<C>
                             {
                                 static C I<C>.
                                     operator +(C a, C b)
                                 {
                                     return a;
                                 }
                             }
                             """;
        const string expected = """
                                interface I<T>
                                    where T : I<T>
                                {
                                    static abstract T operator +(T a, T b);
                                }

                                class C : I<C>
                                {
                                    static C I<C>.operator +(C a, C b)
                                    {
                                        return a;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Wraps statements in a method of a class, with the parameter and helper the statements use
    /// </summary>
    /// <param name="statements">The statements, indented by eight spaces</param>
    /// <returns>The source text</returns>
    private static string WrapInMethod(string statements)
    {
        return $"class C\n{{\n    unsafe void M(object o)\n    {{\n{statements}\n    }}\n\n    void Use(object value)\n    {{\n    }}\n}}";
    }

    #endregion // Methods
}