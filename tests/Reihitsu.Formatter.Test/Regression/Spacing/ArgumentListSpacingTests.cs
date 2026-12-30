using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.Spacing;

/// <summary>
/// Full-pipeline tests for the space in front of an argument list and in front of the brackets of an element access: no space,
/// whatever is invoked, created, or accessed, and whatever constructor the arguments are passed to, while the parentheses of
/// a designation and of a positional pattern keep the author's gap, collapsed
/// </summary>
[TestClass]
public class ArgumentListSpacingTests : FormatterTestsBase
{
    #region Tests

    /// <summary>
    /// Verifies the specification example: the argument lists of invocations and object creations and the brackets of element
    /// accesses lose the space in front of them
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-034")]
    public void SpecExampleArgumentListsAndElementAccessesAreTight()
    {
        // Arrange
        const string input = """
                             using System;
                             using System.Collections.Generic;

                             class C
                             {
                                 int this[int i] => i;

                                 int M(int a, int[] arr, int[][] j, Func<int, int> f, int[] n)
                                 {
                                     M (a, arr, j, f, n);

                                     var l = new List<int> ();
                                     var g = Array.Empty<int> ();
                                     var s = nameof (a);
                                     var e = arr [0] + j[0] [1] + this [a] + f (a);
                                     var c = n? [0];

                                     return arr [a];
                                 }
                             }
                             """;
        const string expected = """
                                using System;
                                using System.Collections.Generic;

                                class C
                                {
                                    int this[int i] => i;

                                    int M(int a, int[] arr, int[][] j, Func<int, int> f, int[] n)
                                    {
                                        M(a, arr, j, f, n);

                                        var l = new List<int>();
                                        var g = Array.Empty<int>();
                                        var s = nameof(a);
                                        var e = arr[0] + j[0][1] + this[a] + f(a);
                                        var c = n?[0];

                                        return arr[a];
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the second specification example: the argument lists of a constructor initializer and of a primary-constructor
    /// base type lose the space in front of them
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-034")]
    public void SpecExampleConstructorInitializerAndBaseTypeArgumentListsAreTight()
    {
        // Arrange
        const string input = """
                             class B
                             {
                                 public B(int a)
                                 {
                                 }

                                 public B() : this (0)
                                 {
                                 }
                             }

                             class D(int a) : B (a);

                             class E : B
                             {
                                 public E() : base (1)
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                class B
                                {
                                    public B(int a)
                                    {
                                    }

                                    public B()
                                        : this(0)
                                    {
                                    }
                                }

                                class D(int a) : B(a);

                                class E : B
                                {
                                    public E()
                                        : base(1)
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the tokens in front of an argument list that the specification examples do not show: the <c>)</c> of an invocation, the
    /// null-forgiving <c>!</c>, a generic name with a run of several spaces behind it, and the names of nested invocations each lose the gap
    /// </summary>
    /// <param name="statement">The statement, written with the gap</param>
    /// <param name="tight">The statement without the gap</param>
    [TestMethod]
    [Requirement("FMT-SPACE-034")]
    [DataRow("        var a = G() (1);", "        var a = G()(1);", DisplayName = "Invocation of an invocation's result")]
    [DataRow("        var b = h! (1);", "        var b = h!(1);", DisplayName = "Invocation behind a null-forgiving operator")]
    [DataRow("        var i = G<int>  (1);", "        var i = G<int>(1);", DisplayName = "Several spaces behind a generic name")]
    [DataRow("        Use(Use (Use (1)));", "        Use(Use(Use(1)));", DisplayName = "Nested invocations")]
    public void TokenInFrontOfAnArgumentListLosesTheGap(string statement, string tight)
    {
        AssertRuleResult(WrapInMethod(statement), WrapInMethod(tight));
    }

    /// <summary>
    /// Verifies the tokens in front of an element access that the specification examples do not show: the null-forgiving <c>!</c>, a literal,
    /// an interpolated string, the <c>}</c> of an array initializer, the <c>)</c> of an object creation and of an invocation, and a name with a
    /// tab behind it each lose the gap
    /// </summary>
    /// <param name="statement">The statement, written with the gap</param>
    /// <param name="tight">The statement without the gap</param>
    [TestMethod]
    [Requirement("FMT-SPACE-034")]
    [DataRow("        var c = arr! [0];", "        var c = arr![0];", DisplayName = "Element access behind a null-forgiving operator")]
    [DataRow("        var d = \"abc\" [0];", "        var d = \"abc\"[0];", DisplayName = "Element access of a string literal")]
    [DataRow("        var e = $\"abc\" [0];", "        var e = $\"abc\"[0];", DisplayName = "Element access of an interpolated string")]
    [DataRow("        var f = new[] { 1 } [0];", "        var f = new[] { 1 }[0];", DisplayName = "Element access of an array creation")]
    [DataRow("        var g = new C () [0];", "        var g = new C()[0];", DisplayName = "Element access of an object creation")]
    [DataRow("        var h = s?.Length.ToString () [0];", "        var h = s?.Length.ToString()[0];", DisplayName = "Element access of a conditional invocation")]
    [DataRow("        var k = arr\t[0];", "        var k = arr[0];", DisplayName = "Tab in front of an element access")]
    public void TokenInFrontOfAnElementAccessLosesTheGap(string statement, string tight)
    {
        AssertRuleResult(WrapInMethod(statement), WrapInMethod(tight));
    }

    /// <summary>
    /// Verifies the element access of <c>base</c>, which the specification names next to <c>this</c>
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-034")]
    public void ElementAccessOfBaseIsTight()
    {
        // Arrange
        const string input = """
                             class B
                             {
                                 public int this[int i] => i;
                             }

                             class D : B
                             {
                                 int M()
                                 {
                                     return base [0];
                                 }
                             }
                             """;
        const string expected = """
                                class B
                                {
                                    public int this[int i] => i;
                                }

                                class D : B
                                {
                                    int M()
                                    {
                                        return base[0];
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the argument list a record's primary-constructor base type passes and the invocation of <c>__arglist</c>, which
    /// the compiler parses as an invocation: both lose the space in front of the parenthesis
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-034")]
    public void RecordBaseTypeAndArglistArgumentListsAreTight()
    {
        // Arrange
        const string input = """
                             record R(int X);

                             record S(int X) : R (X);

                             class C
                             {
                                 void M(int a)
                                 {
                                     N(__arglist (a));
                                 }

                                 void N(__arglist)
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                record R(int X);

                                record S(int X) : R(X);

                                class C
                                {
                                    void M(int a)
                                    {
                                        N(__arglist(a));
                                    }

                                    void N(__arglist)
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the parents of an argument list and an element access besides a statement: a field initializer, an expression
    /// body, a lambda body, an attribute argument, an interpolation hole, and a <c>yield return</c> each lose the gap
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-034")]
    public void ArgumentListsAndElementAccessesInEveryParentAreTight()
    {
        // Arrange
        const string input = """
                             using System;
                             using System.Collections.Generic;

                             class AAttribute : Attribute
                             {
                                 public AAttribute(string s)
                                 {
                                 }
                             }

                             class C
                             {
                                 static readonly int[] s_a = new int[3];

                                 int _f = G (1);

                                 int P => s_a [0];

                                 [A(nameof (C))]
                                 IEnumerable<int> M(int[] arr)
                                 {
                                     Func<int, int> l = x => G (x) + arr [x];
                                     var s = $"{G (1)} {arr [0]}";

                                     yield return G (arr [1]);
                                 }

                                 static int G(int x)
                                 {
                                     return x;
                                 }
                             }
                             """;
        const string expected = """
                                using System;
                                using System.Collections.Generic;

                                class AAttribute : Attribute
                                {
                                    public AAttribute(string s)
                                    {
                                    }
                                }

                                class C
                                {
                                    static readonly int[] s_a = new int[3];

                                    int _f = G(1);

                                    int P => s_a[0];

                                    [A(nameof(C))]
                                    IEnumerable<int> M(int[] arr)
                                    {
                                        Func<int, int> l = x => G(x) + arr[x];
                                        var s = $"{G(1)} {arr[0]}";

                                        yield return G(arr[1]);
                                    }

                                    static int G(int x)
                                    {
                                        return x;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a gap written on one line and the same gap joined by the line-break phase give the same output: both
    /// argument lists and both element accesses come out tight
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-034")]
    [Requirement("FMT-BREAK-039")]
    [Requirement("FMT-BREAK-040")]
    public void GapWrittenOnOneLineAndJoinedGapGiveTheSameOutput()
    {
        AssertRuleResult(WrapInMethod("        Use(G (1));\n        Use(G\n            (2));\n        Use(arr [0]);\n        Use(arr\n            [1]);"),
                         WrapInMethod("        Use(G(1));\n        Use(G(2));\n        Use(arr[0]);\n        Use(arr[1]);"));
    }

    /// <summary>
    /// Verifies the other side of the rule: a parenthesis that opens no list a spacing rule names keeps the author's gap — a
    /// deconstruction's designation and a positional pattern
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-002")]
    public void ParenthesesOfDesignationsAndPositionalPatternsKeepTheirGap()
    {
        // Arrange
        const string input = """
                             using System;

                             class C
                             {
                                 void N()
                                 {
                                     var (a, b) = (1, 2);

                                     var t = (1, 2);
                                     var p = t is var (e, h);
                                     var q = t is ValueTuple<int, int> (1, 2);

                                     foreach (var (c, g) in new[] { (1, 2) })
                                     {
                                     }
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Wraps statements in a method of a class with the parameters and helpers the statements use
    /// </summary>
    /// <param name="statements">The statements, indented by eight spaces</param>
    /// <returns>The source text</returns>
    private static string WrapInMethod(string statements)
    {
        return $"using System;\n\nclass C\n{{\n    int this[int i] => i;\n\n    void M(int[] arr, Func<int, int> h, string s)\n    {{\n{statements}\n    }}\n\n    static Func<int, int> G()\n    {{\n        return x => x;\n    }}\n\n    static int G<T>(int x)\n    {{\n        return x;\n    }}\n\n    static int Use(int x)\n    {{\n        return x;\n    }}\n}}";
    }

    #endregion // Tests
}