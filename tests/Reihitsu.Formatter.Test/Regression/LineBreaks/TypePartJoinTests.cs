using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.LineBreaks;

/// <summary>
/// Full-pipeline tests for the join of a nullable type's <c>?</c>, a pointer type's <c>*</c>, and a type argument list's
/// <c>&lt;</c> onto the token in front of them (FMT-BREAK-076), wherever the type or the generic name stands
/// </summary>
[TestClass]
public class TypePartJoinTests : FormatterTestsBase
{
    #region Methods

    /// <summary>
    /// Verifies the specification example: the three parts join the token in front of them
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-076")]
    public void SpecExampleThePartsOfATypeJoinTheTokenInFrontOfThem()
    {
        // Arrange
        const string input = """
                             using System;
                             using System.Collections.Generic;

                             class C : List
                                 <int>
                             {
                                 int
                                     ? _a;

                                 List
                                     <int> P { get; set; }

                                 unsafe void M(object o)
                                 {
                                     int
                                         * p = null;
                                     int
                                         *
                                         * q = null;
                                     var a = (int

                                         ?)o;
                                     var b = sizeof(int
                                         *);
                                     var c = new List
                                         <int>();
                                     var d = typeof(Dictionary
                                         <,>);
                                     var e = o as int
                                         ? ?? 1;
                                     var f = new int
                                         ?[3];
                                     var g = Array.Empty
                                         <int>();
                                 }
                             }
                             """;
        const string expected = """
                                using System;
                                using System.Collections.Generic;

                                class C : List<int>
                                {
                                    int? _a;

                                    List<int> P { get; set; }

                                    unsafe void M(object o)
                                    {
                                        int* p = null;
                                        int** q = null;
                                        var a = (int?)o;
                                        var b = sizeof(int*);
                                        var c = new List<int>();
                                        var d = typeof(Dictionary<,>);
                                        var e = o as int? ?? 1;
                                        var f = new int?[3];
                                        var g = Array.Empty<int>();
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example of the other side: a conditional expression's <c>?</c> and a type parameter list's
    /// <c>&lt;</c> are not joined
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-076")]
    public void SpecExampleTheSameTokensOfOtherNodesAreNotJoined()
    {
        // Arrange
        const string input = """
                             class C
                                 <T>
                             {
                                 void M(object o)
                                 {
                                     var a = o is int
                                         ? 1 : 2;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                    <T>
                                {
                                    void M(object o)
                                    {
                                        var a = o is int
                                                    ? 1
                                                    : 2;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the declared types inside a method that the specification example does not show, a caught type and the return type of a lambda
    /// included
    /// </summary>
    /// <param name="statement">The statement as written</param>
    /// <param name="expected">The statement as laid out</param>
    [TestMethod]
    [Requirement("FMT-BREAK-076")]
    [DataRow("        foreach (int\n            ? v in xs)\n        {\n        }", "        foreach (int? v in xs)\n        {\n        }", DisplayName = "Foreach variable")]
    [DataRow("        for (int\n            ? i = 0; i < 3; i++)\n        {\n        }", "        for (int? i = 0; i < 3; i++)\n        {\n        }", DisplayName = "For variable")]
    [DataRow("        using (IEnumerator\n            <int> e = null)\n        {\n        }", "        using (IEnumerator<int> e = null)\n        {\n        }", DisplayName = "Using variable")]
    [DataRow("        try\n        {\n        }\n        catch (Failure\n            <int>)\n        {\n        }", "        try\n        {\n        }\n        catch (Failure<int>)\n        {\n        }", DisplayName = "Catch declaration")]
    [DataRow("        ref int\n            ? r = ref n;", "        ref int? r = ref n;", DisplayName = "Ref local")]
    [DataRow("        var r = int\n            ? (int v) => v;", "        var r = int? (int v) => v;", DisplayName = "Return type of a lambda")]
    public void PartOfTheTypeOfALocalDeclarationJoins(string statement, string expected)
    {
        AssertRuleResult(WrapInMethod(statement), WrapInMethod(expected));
    }

    /// <summary>
    /// Verifies the types inside an expression or a pattern that the specification example does not show, with the constructs around the
    /// removed line break
    /// </summary>
    /// <param name="statement">The statement as written</param>
    /// <param name="expected">The statement as laid out</param>
    [TestMethod]
    [Requirement("FMT-BREAK-076")]
    [DataRow("        var r = default(int\n            ?);", "        var r = default(int?);", DisplayName = "Default")]
    [DataRow("        Span<IntPtr> r = stackalloc Pair\n            <int>[3];", "        Span<IntPtr> r = stackalloc Pair<int>[3];", DisplayName = "Stackalloc")]
    [DataRow("        var r = o as List\n            <int>;", "        var r = o as List<int>;", DisplayName = "As expression")]
    [DataRow("        var r = o is List\n            <int>;", "        var r = o is List<int>;", DisplayName = "Type test")]
    [DataRow("        var r = o is List\n            <int> l;", "        var r = o is List<int> l;", DisplayName = "Declaration pattern")]
    [DataRow("        var r = o is List\n            <int> { Count: 1 };", "        var r = o is List<int> { Count: 1 };", DisplayName = "Recursive pattern")]
    [DataRow("        var r = o switch { List\n            <int> => 1, _ => 2 };", "        var r = o switch\n                {\n                    List<int> => 1,\n                    _ => 2\n                };", DisplayName = "Switch arm")]
    [DataRow("        switch (o)\n        {\n            case List\n            <int> l when l.Count > 1:\n                {\n                    Use(l);\n                }\n                break;\n        }", "        switch (o)\n        {\n            case List<int> l when l.Count > 1:\n                {\n                    Use(l);\n                }\n                break;\n        }", DisplayName = "Case label with a when guard")]
    [DataRow("        Use((int\n            ?)o);", "        Use((int?)o);", DisplayName = "Cast inside an argument")]
    public void PartOfATypeInsideAnExpressionOrAPatternJoins(string statement, string expected)
    {
        AssertRuleResult(WrapInMethod(statement), WrapInMethod(expected));
    }

    /// <summary>
    /// Verifies the type argument list behind the name of a method, wherever the name stands
    /// </summary>
    /// <param name="statement">The statement as written</param>
    /// <param name="expected">The statement as laid out</param>
    [TestMethod]
    [Requirement("FMT-BREAK-076")]
    [DataRow("        Func<int> r = Get\n            <int>;", "        Func<int> r = Get<int>;", DisplayName = "Method group")]
    [DataRow("        Get\n            <int>();", "        Get<int>();", DisplayName = "Invocation")]
    [DataRow("        this.Get\n            <int>();", "        this.Get<int>();", DisplayName = "Invocation of a member access")]
    [DataRow("        c?.Get\n            <int>();", "        c?.Get<int>();", DisplayName = "Conditional access")]
    [DataRow("        var r = $\"{Get\n            <int>()}\";", "        var r = $\"{Get<int>()}\";", DisplayName = "Interpolation hole")]
    public void TypeArgumentListOfAMethodNameJoins(string statement, string expected)
    {
        AssertRuleResult(WrapInMethod(statement), WrapInMethod(expected));
    }

    /// <summary>
    /// Verifies the types inside another type: a type argument, a nested type argument list, a tuple element, and a function-pointer parameter
    /// </summary>
    /// <param name="statement">The statement as written</param>
    /// <param name="expected">The statement as laid out</param>
    [TestMethod]
    [Requirement("FMT-BREAK-076")]
    [DataRow("        var r = new List<int\n            ?>();", "        var r = new List<int?>();", DisplayName = "Type argument")]
    [DataRow("        var r = new Dictionary<int, List\n            <int>>();", "        var r = new Dictionary<int, List<int>>();", DisplayName = "Nested type argument list")]
    [DataRow("        (int\n            ?, int) r = default;", "        (int?, int) r = default;", DisplayName = "Tuple element")]
    [DataRow("        delegate*<int\n            ?, void> r = null;", "        delegate*<int?, void> r = null;", DisplayName = "Function-pointer parameter")]
    public void PartOfATypeInsideAnotherTypeJoins(string statement, string expected)
    {
        AssertRuleResult(WrapInMethod(statement), WrapInMethod(expected));
    }

    /// <summary>
    /// Verifies the part of a type behind every last token of an element type
    /// </summary>
    /// <param name="statement">The statement as written</param>
    /// <param name="expected">The statement as laid out</param>
    [TestMethod]
    [Requirement("FMT-BREAK-076")]
    [DataRow("        List<int>\n            ? r = null;", "        List<int>? r = null;", DisplayName = "Behind a type argument list")]
    [DataRow("        int[]\n            ? r = null;", "        int[]? r = null;", DisplayName = "Behind an array rank specifier")]
    [DataRow("        (int, int)\n            ? r = null;", "        (int, int)? r = null;", DisplayName = "Behind a tuple type")]
    [DataRow("        int*\n            * r = null;", "        int** r = null;", DisplayName = "Behind another pointer")]
    [DataRow("        delegate*<int, void>\n            * r = null;", "        delegate*<int, void>* r = null;", DisplayName = "Behind a function-pointer type")]
    public void PartBehindEveryKindOfElementTypeJoins(string statement, string expected)
    {
        AssertRuleResult(WrapInMethod(statement), WrapInMethod(expected));
    }

    /// <summary>
    /// Verifies the part of a type with two or more joined gaps in a row, and across a blank line
    /// </summary>
    /// <param name="statement">The statement as written</param>
    /// <param name="expected">The statement as laid out</param>
    [TestMethod]
    [Requirement("FMT-BREAK-076")]
    [DataRow("        int\n            ?\n            r = null;", "        int? r = null;", DisplayName = "Together with the name behind it")]
    [DataRow("        var r = new int\n            ?\n            [3];", "        var r = new int?[3];", DisplayName = "Together with the rank specifier behind it")]
    [DataRow("        var r = typeof(System\n            .Collections\n            .Generic\n            .List\n            <int>);", "        var r = typeof(System.Collections.Generic.List<int>);", DisplayName = "Together with the parts of a qualified name")]
    [DataRow("        var r = new List\n\n            <int>();", "        var r = new List<int>();", DisplayName = "Across a blank line")]
    public void PartOfATypeJoinsNextToAnotherJoinedGap(string statement, string expected)
    {
        AssertRuleResult(WrapInMethod(statement), WrapInMethod(expected));
    }

    /// <summary>
    /// Verifies the constructs around a removed line break: a conditional expression and a chain stay on one line, while a collection
    /// expression counts the removed line break
    /// </summary>
    /// <param name="statement">The statement as written</param>
    /// <param name="expected">The statement as laid out</param>
    [TestMethod]
    [Requirement("FMT-BREAK-076")]
    [DataRow("        var r = b ? new List\n            <int>() : l0;", "        var r = b ? new List<int>() : l0;", DisplayName = "Conditional expression, which stays on one line")]
    [DataRow("        var r = os.OfType\n            <int>().Where(v => v > 0).ToList();", "        var r = os.OfType<int>().Where(v => v > 0).ToList();", DisplayName = "Chain, which stays on one line")]
    [DataRow("        List<int>[] r = [new List\n            <int>(), null];", "        List<int>[] r = [\n                            new List<int>(),\n                            null\n                        ];", DisplayName = "Collection expression, which counts the removed line break")]
    public void ConstructAroundAJoinedPartOfATypeCountsTheLineBreakByItsKind(string statement, string expected)
    {
        AssertRuleResult(WrapInMethod(statement), WrapInMethod(expected));
    }

    /// <summary>
    /// Verifies the places in a declaration that the specification example does not show
    /// </summary>
    /// <param name="member">The member as written</param>
    /// <param name="expected">The member as laid out</param>
    [TestMethod]
    [Requirement("FMT-BREAK-076")]
    [DataRow("    event Action\n        <int> E;", "    event Action<int> E;", DisplayName = "Event")]
    [DataRow("    int\n        ? N()\n    {\n        return null;\n    }", "    int? N()\n    {\n        return null;\n    }", DisplayName = "Return type of a method")]
    [DataRow("    void N(List\n        <int> a, int\n        ? b)\n    {\n    }", "    void N(List<int> a, int? b)\n    {\n    }", DisplayName = "Parameters")]
    [DataRow("    public static implicit operator List\n        <int>(C c)\n    {\n        return null;\n    }", "    public static implicit operator List<int>(C c)\n    {\n        return null;\n    }", DisplayName = "Conversion operator")]
    [DataRow("    [A\n        <int>]\n    void N()\n    {\n    }", "    [A<int>]\n    void N()\n    {\n    }", DisplayName = "Name of an attribute")]
    [DataRow("    void I\n        <int>.N()\n    {\n    }", "    void I<int>.N()\n    {\n    }", DisplayName = "Explicit interface specifier")]
    [DataRow("    void N<T>()\n        where T : IEnumerable\n        <int>\n    {\n    }", "    void N<T>()\n        where T : IEnumerable<int>\n    {\n    }", DisplayName = "Constraint")]
    [DataRow("    delegate int\n        ? D();", "    delegate int? D();", DisplayName = "Delegate")]
    [DataRow("    Func<object, object> _f = v => (int\n        ?)v;", "    Func<object, object> _f = v => (int?)v;", DisplayName = "Lambda inside an initializer value")]
    public void PartOfATypeInADeclarationJoins(string member, string expected)
    {
        AssertRuleResult(WrapInClass(member), WrapInClass(expected));
    }

    /// <summary>
    /// Verifies the generic names of using directives: each joins, and the directives are ordered as with joined names
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-076")]
    public void GenericNameOfAUsingDirectiveJoins()
    {
        // Arrange
        const string input = """
                             using static X.G
                                 <char>;
                             using static X.G<int>;
                             using static X.G
                                 <byte>;
                             using L = X.G
                                 <int>;

                             class C;
                             """;
        const string expected = """
                                using static X.G<byte>;
                                using static X.G<char>;
                                using static X.G<int>;

                                using L = X.G<int>;

                                class C;
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the other side: the same tokens of other nodes keep the line break in front of them
    /// </summary>
    /// <param name="statement">The statement with the line break</param>
    /// <param name="front">The text at the end of the line in front of the line break</param>
    /// <param name="behind">The text at the start of the line behind the line break</param>
    [TestMethod]
    [Requirement("FMT-BREAK-076")]
    [DataRow("        var r = n\n            * n;", "var r = n", "* n;", DisplayName = "Multiplication")]
    [DataRow("        void N\n            <T>()\n        {\n        }", "void N", "<T>()", DisplayName = "Type parameter list of a local function")]
    public void SameTokenOfAnotherNodeKeepsItsLineBreak(string statement, string front, string behind)
    {
        AssertLineBreakIsKept(WrapInMethod(statement), front, behind);
    }

    /// <summary>
    /// Verifies that none of the three gaps is joined or refused inside a documentation comment
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-076")]
    public void PartOfATypeInsideADocumentationCommentIsUnchanged()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 /// <summary>
                                 /// <see cref="M(int
                                 /// ?)"/>, <see cref="Q(int
                                 /// *)"/>, <see cref="System.Collections.Generic.List
                                 /// {T}"/>
                                 /// </summary>
                                 void M(int? a)
                                 {
                                 }

                                 unsafe void Q(int* a)
                                 {
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Wraps statements in an unsafe method of a class, with the parameters the statements use
    /// </summary>
    /// <param name="statements">The statements, indented by eight spaces</param>
    /// <returns>The source text</returns>
    private static string WrapInMethod(string statements)
    {
        return WrapInClass($"    unsafe void M(object o, int n, int[] xs, object[] os, bool b, C c, List<int> l0)\n    {{\n{statements}\n    }}");
    }

    /// <summary>
    /// Wraps members in a class with the using directives the members use
    /// </summary>
    /// <param name="members">The members, indented by four spaces</param>
    /// <returns>The source text</returns>
    private static string WrapInClass(string members)
    {
        return $"using System;\nusing System.Collections.Generic;\nusing System.Linq;\n\nclass C\n{{\n{members}\n}}";
    }

    #endregion // Methods
}