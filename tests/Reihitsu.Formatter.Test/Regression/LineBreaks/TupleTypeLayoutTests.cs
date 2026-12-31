using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.LineBreaks;

/// <summary>
/// Tests for the layout of a tuple type: on one line wherever it stands, one element per line where a comment, a directive, or
/// disabled text keeps a line break (FMT-BREAK-100)
/// </summary>
[TestClass]
public class TupleTypeLayoutTests : FormatterTestsBase
{
    #region Methods

    /// <summary>
    /// Verifies the specification example: a wrapped tuple type is joined in every position a type can take, and the parameter list
    /// around one is judged on the joined line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-100")]
    [Requirement("FMT-BREAK-063")]
    [Requirement("FMT-BREAK-024")]
    public void SpecExampleATupleTypeIsJoinedWhereverItStands()
    {
        // Arrange
        const string input = """
                             using System;
                             using System.Collections.Generic;

                             using Pair = (int First,
                                           int Second);

                             class Base<T>
                             {
                                 protected T Value;
                             }

                             class C : Base<(int A,
                                             int B)>
                             {
                                 private (int X,

                                          int Y) _first;
                                 private (
                                     int X, int Y
                                     )[] _second;

                                 public (int X,
                                         int Y) A
                                 {
                                     get;
                                     set;
                                 }

                                 (int X,
                                  int Y) M((int A,
                                            int B) p, int q)
                                 {
                                     (int L,
                                      (int M,
                                       int N) K) t = default;
                                     var list = new List<(int A,
                                                          int B)>();
                                     var type = typeof((int,
                                                        int));

                                     foreach ((int A,
                                               int B) item in list)
                                     {
                                     }

                                     return ((int A,
                                              int B))p;
                                 }
                             }

                             delegate (int A,
                                       int B) Handler<T>()
                                 where T : Base<(int,
                                                 int)>;
                             """;
        const string expected = """
                                using System;
                                using System.Collections.Generic;

                                using Pair = (int First, int Second);

                                class Base<T>
                                {
                                    protected T Value;
                                }

                                class C : Base<(int A, int B)>
                                {
                                    private (int X, int Y) _first;
                                    private (int X, int Y)[] _second;

                                    public (int X, int Y) A { get; set; }

                                    (int X, int Y) M((int A, int B) p, int q)
                                    {
                                        (int L, (int M, int N) K) t = default;
                                        var list = new List<(int A, int B)>();
                                        var type = typeof((int, int));

                                        foreach ((int A, int B) item in list)
                                        {
                                        }

                                        return ((int A, int B))p;
                                    }
                                }

                                delegate (int A, int B) Handler<T>()
                                    where T : Base<(int, int)>;
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example: a comment keeps its line break in a tuple type inside an expression, and the tuple type and
    /// the one around it get one element per line, while a comment in a gap without a line break keeps none
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-100")]
    [Requirement("FMT-BREAK-001")]
    [Requirement("FMT-INDENT-012")]
    public void SpecExampleACommentKeepsItsLineBreakAndGivesOneElementPerLine()
    {
        // Arrange
        const string input = """
                             using System.Collections.Generic;

                             class C
                             {
                                 void M()
                                 {
                                     var a = new List<(int A, // c
                                                       int B)>();
                                     var b = new List<(int A, // c
                                                       int B, int D)>();
                                     var d = new List<(int A, int B, // c
                                                       int D)>();
                                     var e = new List<((int A, // c
                                                        int B) X, int Y)>();
                                     var f = new List<(int A, /* c */ int B,
                                                       int D)>();
                                 }
                             }
                             """;
        const string expected = """
                                using System.Collections.Generic;

                                class C
                                {
                                    void M()
                                    {
                                        var a = new List<(int A, // c
                                                          int B)>();
                                        var b = new List<(int A, // c
                                                          int B,
                                                          int D)>();
                                        var d = new List<(int A,
                                                          int B, // c
                                                          int D)>();
                                        var e = new List<((int A, // c
                                                           int B) X,
                                                          int Y)>();
                                        var f = new List<(int A, /* c */ int B, int D)>();
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the change example: the base list behind a primary constructor and an accessor list with an attribute are judged on the
    /// line the tuple type becomes
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-100")]
    [Requirement("FMT-BREAK-087")]
    [Requirement("FMT-BREAK-024")]
    [Requirement("FMT-BREAK-063")]
    public void BaseListAndAttributedAccessorListAreLaidOutBehindTheJoinedTupleType()
    {
        // Arrange
        const string input = """
                             using System;

                             class B(object o)
                             {
                                 protected object O { get; } = o;
                             }

                             class C((int A,
                                      int B) p) : B(p)
                             {
                                 (int X,
                                  int Y) D { [Obsolete] get; set; }
                             }
                             """;
        const string expected = """
                                using System;

                                class B(object o)
                                {
                                    protected object O { get; } = o;
                                }

                                class C((int A, int B) p) : B(p)
                                {
                                    (int X, int Y) D { [Obsolete] get; set; }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the line break in every gap of a tuple type is removed, a blank line included, whatever the number of elements
    /// </summary>
    /// <param name="statement">The statement as written</param>
    /// <param name="expected">The statement as laid out</param>
    [TestMethod]
    [Requirement("FMT-BREAK-100")]
    [Requirement("FMT-BLANK-019")]
    [DataRow("        (\n            int A, int B) r = default;", "        (int A, int B) r = default;", DisplayName = "Behind the opening parenthesis")]
    [DataRow("        (int\n            A, int B) r = default;", "        (int A, int B) r = default;", DisplayName = "Between an element's type and its name")]
    [DataRow("        (int A\n            , int B) r = default;", "        (int A, int B) r = default;", DisplayName = "In front of the comma")]
    [DataRow("        (int A,\n            int B) r = default;", "        (int A, int B) r = default;", DisplayName = "Behind the comma")]
    [DataRow("        (int A, int B\n            ) r = default;", "        (int A, int B) r = default;", DisplayName = "In front of the closing parenthesis")]
    [DataRow("        (\n            int\n            A\n            ,\n            int\n            B\n            ) r = default;", "        (int A, int B) r = default;", DisplayName = "Every gap at once")]
    [DataRow("        (int A,\n\n            int B\n\n            ) r = default;", "        (int A, int B) r = default;", DisplayName = "Blank lines")]
    [DataRow("        (int,\n            int,\n            int) r = default;", "        (int, int, int) r = default;", DisplayName = "Three elements without names")]
    [DataRow("        (int A, int B,\n            int D) r = default;", "        (int A, int B, int D) r = default;", DisplayName = "Partly wrapped")]
    public void EveryGapOfATupleTypeIsJoined(string statement, string expected)
    {
        AssertRuleResult(WrapInMethod(statement), WrapInMethod(expected));
    }

    /// <summary>
    /// Verifies that the line break inside the type of an element of a tuple type is removed
    /// </summary>
    /// <param name="statement">The statement as written</param>
    /// <param name="expected">The statement as laid out</param>
    [TestMethod]
    [Requirement("FMT-BREAK-100")]
    [DataRow("        (List<int\n            > A, int B) r = default;", "        (List<int> A, int B) r = default;", DisplayName = "Type argument list of an element")]
    [DataRow("        (int[\n            ] A, int B) r = default;", "        (int[] A, int B) r = default;", DisplayName = "Array brackets of an element")]
    [DataRow("        (int A, (int,\n            (int,\n            int)) B) r = default;", "        (int A, (int, (int, int)) B) r = default;", DisplayName = "Tuple types nested in each other")]
    public void GapInsideTheTypeOfATupleElementIsJoined(string statement, string expected)
    {
        AssertRuleResult(WrapInMethod(statement), WrapInMethod(expected));
    }

    /// <summary>
    /// Verifies that a tuple type is joined in the declarations inside a method that the specification example does not show
    /// </summary>
    /// <param name="statement">The statement as written</param>
    /// <param name="expected">The statement as laid out</param>
    [TestMethod]
    [Requirement("FMT-BREAK-100")]
    [DataRow("        for ((int A,\n            int B) v = default; v.A < 3; v.A++)\n        {\n        }", "        for ((int A, int B) v = default; v.A < 3; v.A++)\n        {\n        }", DisplayName = "For variable")]
    [DataRow("        Read(out (int A,\n            int B) v);", "        Read(out (int A, int B) v);", DisplayName = "Out declaration")]
    [DataRow("        Func<(int, int), int> r = ((int A,\n            int B) v) => 1;", "        Func<(int, int), int> r = ((int A, int B) v) => 1;", DisplayName = "Lambda parameter")]
    [DataRow("        var r = (int,\n            int) (int v) => (v, v);", "        var r = (int, int) (int v) => (v, v);", DisplayName = "Return type of a lambda")]
    [DataRow("        ref (int A,\n            int B) r = ref Get();", "        ref (int A, int B) r = ref Get();", DisplayName = "Ref local")]
    [DataRow("        (int A,\n            int B)? r = null;", "        (int A, int B)? r = null;", DisplayName = "Nullable tuple type")]
    [DataRow("        (int A,\n            int B)* r = null;", "        (int A, int B)* r = null;", DisplayName = "Pointer to a tuple type")]
    [DataRow("        delegate*<(int,\n            int), void> r = null;", "        delegate*<(int, int), void> r = null;", DisplayName = "Function-pointer parameter")]
    public void TupleTypeOfADeclarationInsideAMethodIsJoined(string statement, string expected)
    {
        AssertRuleResult(WrapInMethod(statement), WrapInMethod(expected));
    }

    /// <summary>
    /// Verifies that a tuple type is joined in the expressions and patterns that the specification example does not show
    /// </summary>
    /// <param name="statement">The statement as written</param>
    /// <param name="expected">The statement as laid out</param>
    [TestMethod]
    [Requirement("FMT-BREAK-100")]
    [DataRow("        var r = default((int,\n            int));", "        var r = default((int, int));", DisplayName = "Default")]
    [DataRow("        var r = new (int,\n            int)[3];", "        var r = new (int, int)[3];", DisplayName = "Array creation")]
    [DataRow("        var r = Get<(int,\n            int)>();", "        var r = Get<(int, int)>();", DisplayName = "Type argument of an invocation")]
    [DataRow("        var r = o is (int,\n            int)[];", "        var r = o is (int, int)[];", DisplayName = "Type test")]
    [DataRow("        var r = o as List<(int,\n            int)>;", "        var r = o as List<(int, int)>;", DisplayName = "As expression")]
    [DataRow("        var r = o is List<(int,\n            int)> v;", "        var r = o is List<(int, int)> v;", DisplayName = "Declaration pattern")]
    [DataRow("        var r = o is List<(int,\n            int)> { Count: 1 };", "        var r = o is List<(int, int)> { Count: 1 };", DisplayName = "Recursive pattern")]
    [DataRow("        var r = $\"{Get<(int,\n            int)>()}\";", "        var r = $\"{Get<(int, int)>()}\";", DisplayName = "Interpolation hole")]
    public void TupleTypeInsideAnExpressionIsJoined(string statement, string expected)
    {
        AssertRuleResult(WrapInMethod(statement), WrapInMethod(expected));
    }

    /// <summary>
    /// Verifies that a tuple type is joined inside a construct whose layout depends on its line breaks: an argument list, a conditional
    /// expression, and a tuple stay on one line, while a collection expression counts the removed line break
    /// </summary>
    /// <param name="statement">The statement as written</param>
    /// <param name="expected">The statement as laid out</param>
    [TestMethod]
    [Requirement("FMT-BREAK-100")]
    [DataRow("        Use(new List<(int A,\n            int B)>(), 1);", "        Use(new List<(int A, int B)>(), 1);", DisplayName = "Argument, whose list stays on one line")]
    [DataRow("        var r = o is List<(int A,\n            int B)> ? 1 : 2;", "        var r = o is List<(int A, int B)> ? 1 : 2;", DisplayName = "Conditional expression, which stays on one line")]
    [DataRow("        var r = (new List<(int A,\n            int B)>(), 1);", "        var r = (new List<(int A, int B)>(), 1);", DisplayName = "Tuple expression")]
    [DataRow("        object[] r = [new List<(int A,\n            int B)>(), 1];", "        object[] r = [\n                         new List<(int A, int B)>(),\n                         1\n                     ];", DisplayName = "Collection expression, which counts the removed line break")]
    public void ConstructAroundAJoinedTupleTypeCountsTheLineBreakByItsKind(string statement, string expected)
    {
        AssertRuleResult(WrapInMethod(statement), WrapInMethod(expected));
    }

    /// <summary>
    /// Verifies that a tuple type is joined in the positions of a declaration that the specification example does not show
    /// </summary>
    /// <param name="member">The member as written</param>
    /// <param name="expected">The member as laid out</param>
    [TestMethod]
    [Requirement("FMT-BREAK-100")]
    [DataRow("    [Obsolete]\n    private (int A,\n        int B) _f;", "    [Obsolete]\n    private (int A, int B) _f;", DisplayName = "Field with an attribute")]
    [DataRow("    event Action<(int A,\n        int B)> E;", "    event Action<(int A, int B)> E;", DisplayName = "Event")]
    [DataRow("    void N([A] (int A,\n        int B) a, int b)\n    {\n    }", "    void N([A] (int A, int B) a, int b)\n    {\n    }", DisplayName = "Parameter with an attribute")]
    [DataRow("    ref (int A,\n        int B) N()\n    {\n        return ref _f;\n    }", "    ref (int A, int B) N()\n    {\n        return ref _f;\n    }", DisplayName = "Ref return type")]
    [DataRow("    public static implicit operator (int A,\n        int B)(C c)\n    {\n        return default;\n    }", "    public static implicit operator (int A, int B)(C c)\n    {\n        return default;\n    }", DisplayName = "Conversion operator")]
    [DataRow("    void I<(int,\n        int)>.N()\n    {\n    }", "    void I<(int, int)>.N()\n    {\n    }", DisplayName = "Explicit interface specifier")]
    public void TupleTypeInADeclarationIsJoinedWhereverItStands(string member, string expected)
    {
        AssertRuleResult(WrapInClass(member), WrapInClass(expected));
    }

    /// <summary>
    /// Verifies that a comment, a directive, disabled text, or a line break inside the text of a comment between two elements gives a tuple
    /// type inside an expression one element per line
    /// </summary>
    /// <param name="statement">The statement as written</param>
    /// <param name="expected">The statement as laid out</param>
    [TestMethod]
    [Requirement("FMT-BREAK-100")]
    [Requirement("FMT-BREAK-001")]
    [Requirement("FMT-INDENT-012")]
    [DataRow("        var r = new List<(int A,\n                          // c\n                          int B, int D)>();", "        var r = new List<(int A,\n\n                          // c\n                          int B,\n                          int D)>();", DisplayName = "Comment on its own line")]
    [DataRow("        var r = new List<(int A,\n                          /** c */\n                          int B, int D)>();", "        var r = new List<(int A,\n\n                          /** c */\n                          int B,\n                          int D)>();", DisplayName = "Documentation comment on its own line")]
    [DataRow("        var r = new List<(int A, /* c */\n                          int B, int D)>();", "        var r = new List<(int A, /* c */\n                          int B,\n                          int D)>();", DisplayName = "Block comment in front of the line break")]
    [DataRow("        var r = new List<(int A, /* x\ny */\n                          int B, int D)>();", "        var r = new List<(int A, /* x\ny */\n                          int B,\n                          int D)>();", DisplayName = "Line break inside a block comment")]
    [DataRow("        var r = new List<(int A,\n#pragma warning disable CS0618\n                          int B, int D)>();", "        var r = new List<(int A,\n#pragma warning disable CS0618\n                          int B,\n                          int D)>();", DisplayName = "Pragma directive")]
    [DataRow("        var r = new List<(int A,\n#if X\n                          int B,\n#endif\n                          int D, int E)>();", "        var r = new List<(int A,\n#if X\n                          int B,\n#endif\n                          int D,\n                          int E)>();", DisplayName = "Disabled text")]
    public void LineBreakThatStaysBetweenTwoElementsGivesATupleTypeOneElementPerLine(string statement, string expected)
    {
        AssertRuleResult(WrapInMethod(statement), WrapInMethod(expected));
    }

    /// <summary>
    /// Verifies that a comment next to a parenthesis, inside an element, or in only one gap, also next to a line break that is joined, gives a
    /// tuple type inside an expression one element per line, and a nested tuple type the one around it
    /// </summary>
    /// <param name="statement">The statement as written</param>
    /// <param name="expected">The statement as laid out</param>
    [TestMethod]
    [Requirement("FMT-BREAK-100")]
    [Requirement("FMT-BREAK-001")]
    [Requirement("FMT-INDENT-012")]
    [DataRow("        var r = new List<( // c\n                          int A, int B)>();", "        var r = new List<( // c\n                          int A,\n                          int B)>();", DisplayName = "Behind the opening parenthesis")]
    [DataRow("        var r = new List<(int A, int B // c\n                          )>();", "        var r = new List<(int A,\n                          int B // c\n                          )>();", DisplayName = "In front of the closing parenthesis")]
    [DataRow("        var r = new List<(int // c\n                          A, int B)>();", "        var r = new List<(int // c\n                          A,\n                          int B)>();", DisplayName = "Between an element's type and its name")]
    [DataRow("        var r = new List<(int A, // c\n                          int B, List<int\n                          > D)>();", "        var r = new List<(int A, // c\n                          int B,\n                          List<int> D)>();", DisplayName = "Line break in another element")]
    [DataRow("        var r = new List<(int X, (int A, // c\n                          int B) Y, int Z)>();", "        var r = new List<(int X,\n                          (int A, // c\n                           int B) Y,\n                          int Z)>();", DisplayName = "Tuple type in the middle of another one")]
    public void LineBreakThatStaysInAnotherGapGivesATupleTypeOneElementPerLine(string statement, string expected)
    {
        AssertRuleResult(WrapInMethod(statement), WrapInMethod(expected));
    }

    /// <summary>
    /// Wraps statements in an unsafe method of a class
    /// </summary>
    /// <param name="statements">The statements, indented by eight spaces</param>
    /// <returns>The source text</returns>
    private static string WrapInMethod(string statements)
    {
        return WrapInClass($"    unsafe void M(object o, void* p)\n    {{\n{statements}\n    }}");
    }

    /// <summary>
    /// Wraps members in a class with the using directives the members use
    /// </summary>
    /// <param name="members">The members, indented by four spaces</param>
    /// <returns>The source text</returns>
    private static string WrapInClass(string members)
    {
        return $"using System;\nusing System.Collections.Generic;\n\nclass C\n{{\n{members}\n}}";
    }

    #endregion // Methods
}