using System;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Spacing;
using Reihitsu.Analyzer.Rules.Spacing;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH6006OpeningParenthesisMustBeSpacedCorrectlyAnalyzer"/> and <see cref="RH6006OpeningParenthesisMustBeSpacedCorrectlyCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH6006OpeningParenthesisMustBeSpacedCorrectlyAnalyzerTests : BatchCodeFixTestsBase<RH6006OpeningParenthesisMustBeSpacedCorrectlyAnalyzer, RH6006OpeningParenthesisMustBeSpacedCorrectlyCodeFixProvider>
{
    #region Methods

    /// <summary>
    /// Verifies that the space in the checked gap is reported once, and that the fix deletes it
    /// </summary>
    /// <param name="code">The code, with <c>@</c> in the checked gap</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifySpaceIsReportedAndDeleted(string code)
    {
        await Verify(code.Replace("@", "{|RH6006: |}"), code.Replace("@", string.Empty));
    }

    #endregion // Methods

    #region Tests

    /// <summary>
    /// Verifies that clean code does not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6006-001")]
    public async Task VerifyNoDiagnosticsWhenCodeIsClean()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        if (true)
                                        {
                                        }
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the issue is detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6006-001")]
    [Requirement("RH6006-002")]
    [Requirement("RH6006-003")]
    [Requirement("SHARED-WS-001")]
    public async Task VerifyIssueIsDetectedAndFixed()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    int Method()
                                    {
                                        return ({|#0: |}0);
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     int Method()
                                     {
                                         return (0);
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH6006OpeningParenthesisMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the whitespace between an opening parenthesis and a comment on its line is not
    /// reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6006-001")]
    [Requirement("SHARED-SPACING-001")]
    public async Task VerifyWhitespaceBehindAnOpeningParenthesisInFrontOfACommentIsNotReported()
    {
        const string testData = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        M( /* c */ a);
                                        M( // c
                                            a);
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that whitespace after an opening parenthesis is reported and deleted when the closing parenthesis or
    /// the end of the line follows it, and that a parenthesis directly followed by a line break is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6006-001")]
    [Requirement("RH6006-002")]
    [Requirement("RH6006-003")]
    public async Task VerifyWhitespaceBeforeClosingParenthesisAndAtTheEndOfTheLineIsDetectedAndFixed()
    {
        const string testData = "internal class TestClass\n"
                                + "{\n"
                                + "    void Method(int a)\n"
                                + "    {\n"
                                + "        Method({|#0:  |}a);\n"
                                + "        Other({|#1: |});\n"
                                + "        Method({|#2:   |}\n"
                                + "            a);\n"
                                + "        Method(\n"
                                + "            a);\n"
                                + "    }\n"
                                + "\n"
                                + "    void Other()\n"
                                + "    {\n"
                                + "    }\n"
                                + "}";
        const string fixedData = "internal class TestClass\n"
                                 + "{\n"
                                 + "    void Method(int a)\n"
                                 + "    {\n"
                                 + "        Method(a);\n"
                                 + "        Other();\n"
                                 + "        Method(\n"
                                 + "            a);\n"
                                 + "        Method(\n"
                                 + "            a);\n"
                                 + "    }\n"
                                 + "\n"
                                 + "    void Other()\n"
                                 + "    {\n"
                                 + "    }\n"
                                 + "}";

        await Verify(testData, fixedData, Diagnostics(RH6006OpeningParenthesisMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat, 3));
    }

    /// <summary>
    /// Verifies that a comment on a later line of the token gap withholds the fix while the diagnostic is still reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6006-001")]
    [Requirement("RH6006-003")]
    [Requirement("SHARED-WS-002")]
    public async Task VerifyFixIsNotOfferedWhenACommentIsOnALaterLineOfTheGap()
    {
        const string testData = "internal class TestClass\n"
                                + "{\n"
                                + "    void Method(int a)\n"
                                + "    {\n"
                                + "        Method({|#0:  |}\n"
                                + "            // first argument\n"
                                + "            a);\n"
                                + "    }\n"
                                + "}";

        await Verify(testData, Diagnostics(RH6006OpeningParenthesisMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat));

        var spanStart = testData.IndexOf("{|#0:", StringComparison.Ordinal);
        var actions = await GetCodeFixActionsAsync(testData.Replace("{|#0:  |}", "  "),
                                                   RH6006OpeningParenthesisMustBeSpacedCorrectlyAnalyzer.DiagnosticId,
                                                   root => Location.Create(root.SyntaxTree, new TextSpan(spanStart, 2)));

        Assert.IsEmpty(actions, "The comment sits in the token gap of the reported whitespace run; the fix must be withheld.");
    }

    /// <summary>
    /// Verifies that a directive in the token gap withholds the fix while the diagnostic is still reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6006-001")]
    [Requirement("RH6006-003")]
    [Requirement("SHARED-WS-002")]
    public async Task VerifyFixIsNotOfferedWhenADirectiveIsInTheGap()
    {
        const string testData = "internal class TestClass\n"
                                + "{\n"
                                + "    void Method(int a)\n"
                                + "    {\n"
                                + "        Method({|#0:  |}\n"
                                + "#if FEATURE\n"
                                + "#endif\n"
                                + "            a);\n"
                                + "    }\n"
                                + "}";

        await Verify(testData, Diagnostics(RH6006OpeningParenthesisMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat));

        var spanStart = testData.IndexOf("{|#0:", StringComparison.Ordinal);
        var actions = await GetCodeFixActionsAsync(testData.Replace("{|#0:  |}", "  "),
                                                   RH6006OpeningParenthesisMustBeSpacedCorrectlyAnalyzer.DiagnosticId,
                                                   root => Location.Create(root.SyntaxTree, new TextSpan(spanStart, 2)));

        Assert.IsEmpty(actions, "The directive sits in the token gap of the reported whitespace run; the fix must be withheld.");
    }

    /// <summary>
    /// Verifies that a comment on the line below the next token, outside the token gap, does not withhold the fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6006-003")]
    [Requirement("SHARED-WS-001")]
    [Requirement("SHARED-WS-002")]
    public async Task VerifyFixIsOfferedWhenACommentFollowsTheNextToken()
    {
        const string source = """
                              internal class TestClass
                              {
                                  void Method(int a)
                                  {
                                      Method({|RH6006: |}a
                                             /* note */
                                             );
                                  }
                              }
                              """;
        const string fixedSource = """
                                   internal class TestClass
                                   {
                                       void Method(int a)
                                       {
                                           Method(a
                                                  /* note */
                                                  );
                                       }
                                   }
                                   """;

        await Verify(source, fixedSource);
    }

    /// <summary>
    /// Verifies the example of the requirement: a space in front of every listed argument list and parameter list is reported,
    /// and a lambda's parameters, a gap with a comment, and a parenthesis on its own line are not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6006-002")]
    [Requirement("RH6006-004")]
    [Requirement("SHARED-SPACING-001")]
    public async Task SpecExampleWhitespaceInFrontOfAnArgumentListOrAParameterListIsReported()
    {
        const string testData = """
                                using System;
                                using System.Collections.Generic;

                                class B
                                {
                                    public B(int a)
                                    {
                                    }

                                    ~B{|RH6006: |}()
                                    {
                                    }

                                    public static B operator +{|RH6006: |}(B a, B b) => a;

                                    public static implicit operator int{|RH6006: |}(B b) => 0;
                                }

                                class D : B
                                {
                                    [Obsolete{|RH6006: |}("old")]
                                    public D{|RH6006: |}()
                                        : base{|RH6006: |}(1)
                                    {
                                    }

                                    int M{|RH6006: |}(int a)
                                    {
                                        var l = new List<int>{|RH6006: |}();
                                        var s = nameof{|RH6006: |}(a);
                                        B b = new{|RH6006:→|}(2);
                                        List<int> w = [with{|RH6006: |}(4), 1];

                                        void L{|RH6006: |}(int y)
                                        {
                                        }

                                        Action<int> d = delegate{|RH6006: |}(int x)
                                                        {
                                                        };
                                        Func<int, int> f = static (z) => z;

                                        M /* c */ (a);
                                        M
                                            (a);

                                        return M{|RH6006:  |}(a);
                                    }
                                }

                                class E{|RH6006: |}(int a) : B{|RH6006: |}(a);

                                class G<T>
                                    where T : new{|RH6006: |}()
                                {
                                }

                                static class H
                                {
                                    extension{|RH6006: |}(string s)
                                    {
                                    }
                                }

                                union U{|RH6006: |}(int, string);

                                delegate void F{|RH6006: |}(int x);
                                """;

        await Verify(ExpandWhitespaceMarkers(testData));
    }

    /// <summary>
    /// Verifies that the space in front of the argument list of an invocation, of <c>nameof</c>, and of <c>__arglist</c> is
    /// reported once, whatever token stands in front of it, and that the fix deletes it
    /// </summary>
    /// <param name="code">The code, with <c>@</c> in the checked gap</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("class C { void M() { M@(); } }", DisplayName = "Invocation")]
    [DataRow("class C { void M<T>() { M<int>@(); } }", DisplayName = "Generic invocation")]
    [DataRow("class C { System.Action F() => null; void M() { F()@(); } }", DisplayName = "Invocation behind a parenthesis")]
    [DataRow("class C { void M(System.Action[] a) { a[0]@(); } }", DisplayName = "Invocation behind a bracket")]
    [DataRow("class C { void M(System.Action a) { a?.Invoke@(); } }", DisplayName = "Invocation in a conditional access")]
    [DataRow("class C { void M(System.Action a) { a!@(); } }", DisplayName = "Invocation behind a null-forgiving operator")]
    [DataRow("class C { string M(int a) => nameof@(a); }", DisplayName = "nameof")]
    [DataRow("class C { void M(__arglist) { M(__arglist@(1)); } }", DisplayName = "__arglist")]
    [Requirement("RH6006-002")]
    [Requirement("RH6006-003")]
    [Requirement("RH6006-004")]
    public async Task SpaceInFrontOfAnInvocationArgumentListIsReportedAndDeleted(string code)
    {
        await VerifySpaceIsReportedAndDeleted(code);
    }

    /// <summary>
    /// Verifies that the space in front of the argument list of an object creation, a constructor initializer, a
    /// primary-constructor base type, and the <c>with</c> element of a collection expression is reported once, and that the fix
    /// deletes it
    /// </summary>
    /// <param name="code">The code, with <c>@</c> in the checked gap</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("class C { object M() => new C@(); }", DisplayName = "Object creation")]
    [DataRow("class C { object M() => new System.Collections.Generic.List<int>@(); }", DisplayName = "Generic object creation")]
    [DataRow("class C { C M() => new@(); }", DisplayName = "Target-typed object creation")]
    [DataRow("class C { C() : base@() { } }", DisplayName = "Base constructor initializer")]
    [DataRow("class C { C() : this@(1) { } C(int a) { } }", DisplayName = "This constructor initializer")]
    [DataRow("class B(int a) { int F = a; } class C(int a) : B@(a);", DisplayName = "Primary-constructor base type")]
    [DataRow("class C { System.Collections.Generic.List<int> M() => [with@(4), 1]; }", DisplayName = "Collection-expression with element")]
    [Requirement("RH6006-002")]
    [Requirement("RH6006-003")]
    [Requirement("RH6006-004")]
    public async Task SpaceInFrontOfAConstructorArgumentListIsReportedAndDeleted(string code)
    {
        await VerifySpaceIsReportedAndDeleted(code);
    }

    /// <summary>
    /// Verifies that the space in front of the argument list of an attribute is reported once, and that the fix deletes it
    /// </summary>
    /// <param name="code">The code, with <c>@</c> in the checked gap</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("[System.Obsolete@(\"old\")] class C;", DisplayName = "Attribute")]
    [DataRow("class A<T> : System.Attribute; [A<int>@()] class C;", DisplayName = "Generic attribute")]
    [Requirement("RH6006-002")]
    [Requirement("RH6006-003")]
    [Requirement("RH6006-004")]
    public async Task SpaceInFrontOfAnAttributeArgumentListIsReportedAndDeleted(string code)
    {
        await VerifySpaceIsReportedAndDeleted(code);
    }

    /// <summary>
    /// Verifies that the space in front of the parameter list of a method, a constructor, a finalizer, a local function, and an
    /// anonymous method is reported once, and that the fix deletes it
    /// </summary>
    /// <param name="code">The code, with <c>@</c> in the checked gap</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("class C { void M@(int a) { } }", DisplayName = "Method")]
    [DataRow("class C { void M<T>@(T a) { } }", DisplayName = "Generic method")]
    [DataRow("interface I { void M@(); } class C : I { void I.M@() { } }", DisplayName = "Explicit interface implementation")]
    [DataRow("class C { C@() { } static C@() { } }", DisplayName = "Constructors")]
    [DataRow("class C { ~C@() { } }", DisplayName = "Finalizer")]
    [DataRow("class C { void M() { void L@(int a) { } } }", DisplayName = "Local function")]
    [DataRow("class C { System.Action<int> F = delegate@(int a) { }; }", DisplayName = "Anonymous method")]
    [DataRow("class C { System.Action<int> F = static delegate@(int a) { }; }", DisplayName = "Static anonymous method")]
    [Requirement("RH6006-002")]
    [Requirement("RH6006-003")]
    [Requirement("RH6006-004")]
    public async Task SpaceInFrontOfAMethodOrFunctionParameterListIsReportedAndDeleted(string code)
    {
        await VerifySpaceIsReportedAndDeleted(code);
    }

    /// <summary>
    /// Verifies that the space in front of the parameter list of an operator is reported once, whatever token stands in front of
    /// it, and that the fix deletes it
    /// </summary>
    /// <param name="code">The code, with <c>@</c> in the checked gap</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("class C { public static C operator +@(C a, C b) => a; }", DisplayName = "Operator symbol")]
    [DataRow("class C { public static bool operator true@(C a) => true; public static bool operator false@(C a) => false; }", DisplayName = "Operator keyword")]
    [DataRow("class C { public static implicit operator int@(C a) => 0; }", DisplayName = "Conversion operator")]
    [DataRow("class C { public static implicit operator (int, int)@(C a) => default; }", DisplayName = "Conversion operator to a tuple")]
    [DataRow("class C { public static implicit operator int[]@(C a) => null; }", DisplayName = "Conversion operator to an array")]
    [Requirement("RH6006-002")]
    [Requirement("RH6006-003")]
    [Requirement("RH6006-004")]
    public async Task SpaceInFrontOfAnOperatorParameterListIsReportedAndDeleted(string code)
    {
        await VerifySpaceIsReportedAndDeleted(code);
    }

    /// <summary>
    /// Verifies that the space in front of the parameter list of a delegate, a primary constructor, and an extension block, and
    /// of the case types of a union, is reported once, and that the fix deletes it
    /// </summary>
    /// <param name="code">The code, with <c>@</c> in the checked gap</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("delegate void D@(int a);", DisplayName = "Delegate")]
    [DataRow("delegate void D<T>@(T a);", DisplayName = "Generic delegate")]
    [DataRow("class C@(int a) { int F = a; }", DisplayName = "Class with a primary constructor")]
    [DataRow("struct S<T>@(T a) { T F = a; }", DisplayName = "Generic struct with a primary constructor")]
    [DataRow("record R@(int A);", DisplayName = "Record")]
    [DataRow("record struct R@(int A);", DisplayName = "Record struct")]
    [DataRow("static class C { extension@(string s) { } }", DisplayName = "Extension block")]
    [DataRow("static class C { extension<T>@(T s) { } }", DisplayName = "Generic extension block")]
    [DataRow("union U@(int, string);", DisplayName = "Union")]
    [Requirement("RH6006-002")]
    [Requirement("RH6006-003")]
    [Requirement("RH6006-004")]
    public async Task SpaceInFrontOfATypeParenthesisIsReportedAndDeleted(string code)
    {
        await VerifySpaceIsReportedAndDeleted(code);
    }

    /// <summary>
    /// Verifies that the space in front of the parenthesis of the <c>new()</c> constraint is reported once, and that the fix
    /// deletes it
    /// </summary>
    /// <param name="code">The code, with <c>@</c> in the checked gap</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("class C<T> where T : new@() { }", DisplayName = "Constructor constraint")]
    [Requirement("RH6006-002")]
    [Requirement("RH6006-003")]
    [Requirement("RH6006-004")]
    public async Task SpaceInFrontOfAConstructorConstraintParenthesisIsReportedAndDeleted(string code)
    {
        await VerifySpaceIsReportedAndDeleted(code);
    }

    /// <summary>
    /// Verifies the example of the requirement: a space between <c>typeof</c>, <c>default</c>, <c>sizeof</c>, <c>checked</c>, or
    /// <c>unchecked</c> and its parenthesis is reported, and one that touches a comment is not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6006-005")]
    [Requirement("SHARED-SPACING-001")]
    public async Task SpecExampleWhitespaceBehindAKeywordInFrontOfItsParenthesisIsReported()
    {
        const string testData = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        var t = typeof{|RH6006: |}(C);
                                        var d = default{|RH6006: |}(int);
                                        var s = sizeof{|RH6006: |}(int);
                                        var c = checked{|RH6006: |}(a + 1);
                                        var u = unchecked{|RH6006: |}(a + 1);
                                        var v = typeof /* c */ (int);
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the space between each of the five keywords and its parenthesis is reported once, and that the fix deletes
    /// it
    /// </summary>
    /// <param name="code">The code, with <c>@</c> in the checked gap</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("class C { object M(int a) => typeof@(int); }", DisplayName = "typeof")]
    [DataRow("class C { object M(int a) => default@(int); }", DisplayName = "default")]
    [DataRow("class C { object M(int a) => sizeof@(int); }", DisplayName = "sizeof")]
    [DataRow("class C { object M(int a) => checked@(a + 1); }", DisplayName = "checked")]
    [DataRow("class C { object M(int a) => unchecked@(a + 1); }", DisplayName = "unchecked")]
    [Requirement("RH6006-002")]
    [Requirement("RH6006-003")]
    [Requirement("RH6006-005")]
    public async Task SpaceBetweenAKeywordAndItsParenthesisIsReportedAndDeleted(string code)
    {
        await Verify(code.Replace("@", "{|RH6006: |}"), code.Replace("@", string.Empty));
    }

    /// <summary>
    /// Verifies the example of the requirement: a space in front of a parenthesis that opens no argument list, no parameter list,
    /// and no keyword's own parenthesis is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6006-006")]
    public async Task SpecExampleWhitespaceInFrontOfAnotherParenthesisIsNotReported()
    {
        const string testData = """
                                using System;

                                class C
                                {
                                    static (int, int) M(int a, object o)
                                    {
                                        var x = 2 * (a + 1);
                                        var y = (long) (a);
                                        var p = o is ValueTuple<int, int> (1, 2);
                                        var q = o is (1 or 2);
                                        var (u, w) = M(1, o);
                                        var n = new (int, int)[2];
                                        Func<int, int> f = static (z) => z;
                                        Func<int, int> g = int (z) => z;
                                        var r = __makeref (a);

                                        switch (a)
                                        {
                                            case (3):
                                                return (a, 3);
                                        }

                                        if (p)
                                        {
                                            return (a, 1);
                                        }

                                        return default;
                                    }

                                    public static implicit operator (int, int)(C c) => (0, 0);
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a space in front of the parenthesis of an operand behind a keyword or a cast, of a typed-reference keyword,
    /// and of a statement header is not reported
    /// </summary>
    /// <param name="code">The code, without a reported gap</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("class C { int M(int a) { return (a); } }", DisplayName = "return")]
    [DataRow("class C { async System.Threading.Tasks.Task M(System.Threading.Tasks.Task t) { await (t); } }", DisplayName = "await")]
    [DataRow("class C { void M(System.Exception e) { throw (e); } }", DisplayName = "throw")]
    [DataRow("class C { void M(int[] x) { foreach (var a in (x)) { } } }", DisplayName = "in of a foreach statement")]
    [DataRow("class C { object M(object o) => (string) (o); }", DisplayName = "Cast operand")]
    [DataRow("class C { void M(int a) { var r = __makeref (a); var t = __reftype (r); var v = __refvalue (r, int); } }", DisplayName = "Typed references")]
    [DataRow("class C { void M(int a) { if (a > 0) { } while (a > 0) { } lock (this) { } } }", DisplayName = "Statement headers")]
    [Requirement("RH6006-006")]
    public async Task SpaceInFrontOfAnOperandOrAStatementHeaderIsNotReported(string code)
    {
        await Verify(code);
    }

    /// <summary>
    /// Verifies that a space in front of the parenthesis of a positional pattern, a parenthesized pattern, and a <c>when</c>
    /// condition is not reported
    /// </summary>
    /// <param name="code">The code, without a reported gap</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("class C { int M(object o) => o switch { System.ValueTuple<int, int> (1, 2) => 1, _ => 0 }; }", DisplayName = "Positional pattern in an arm")]
    [DataRow("class C { bool M(object o) => o is not (1 or 2); }", DisplayName = "Parenthesized pattern")]
    [DataRow("class C { int M(int a) => a switch { 1 when (a > 0) => 1, _ => 0 }; }", DisplayName = "when")]
    [Requirement("RH6006-006")]
    public async Task SpaceInFrontOfAPatternOrAGuardIsNotReported(string code)
    {
        await Verify(code);
    }

    /// <summary>
    /// Verifies that a space in front of the parenthesis of a tuple type, a parenthesized designation, and a lambda parameter
    /// list is not reported, also where its neighbours look like those of a parameter list
    /// </summary>
    /// <param name="code">The code, without a reported gap</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("class C { object M() => new (int, int)[2]; }", DisplayName = "Tuple type behind new")]
    [DataRow("class C { static (int, int) M() => (1, 2); }", DisplayName = "Tuple type behind a modifier")]
    [DataRow("class C { void M() { var (a, b) = (1, 2); } }", DisplayName = "Parenthesized designation")]
    [DataRow("class C { System.Func<int, System.Threading.Tasks.Task<int>> F = async (a) => await System.Threading.Tasks.Task.FromResult(a); }", DisplayName = "Asynchronous lambda")]
    [DataRow("class C { System.Func<int, int> F = static (a) => a; }", DisplayName = "Static lambda")]
    [DataRow("class C { System.Func<int, int> F = int (int a) => a; }", DisplayName = "Lambda with a return type")]
    [Requirement("RH6006-006")]
    public async Task SpaceInFrontOfATupleTypeADesignationOrALambdaParameterListIsNotReported(string code)
    {
        await Verify(code);
    }

    /// <summary>
    /// Verifies that whitespace that ends the line of the token in front of a parenthesis is not reported when the parenthesis
    /// starts its line, also behind a directive and a comment on the lines between them, and behind a
    /// form feed in front of its indentation
    /// </summary>
    /// <param name="gap">The gap between the name and the parenthesis</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n            ", DisplayName = "Line break")]
    [DataRow("  \n            ", DisplayName = "Spaces and a line break")]
    [DataRow("\t\n            ", DisplayName = "Tab and a line break")]
    [DataRow("  \n#pragma warning disable CS0168\n            ", DisplayName = "Directive")]
    [DataRow("  \n#if FEATURE\n#endif\n            ", DisplayName = "Conditional directives")]
    [DataRow("  \n            // c\n            ", DisplayName = "Comment on a line of its own")]
    [DataRow("\n\f            ", DisplayName = "Form feed in front of the indentation, LF")]
    [DataRow("\r\n\f            ", DisplayName = "Form feed in front of the indentation, CRLF")]
    [Requirement("RH6006-004")]
    public async Task ParenthesisThatStartsItsLineIsNotReported(string gap)
    {
        var testData = $$"""
                         class C
                         {
                             void M(int a)
                             {
                                 M{{gap}}(a);
                             }
                         }
                         """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the example of the requirement: whitespace on both sides of one parenthesis is reported once per side, and one
    /// Fix All application deletes both runs
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH6006-002")]
    [Requirement("RH6006-003")]
    [Requirement("SHARED-FIX-002")]
    public async Task SpecExampleWhitespaceOnBothSidesOfAParenthesisIsReportedPerSide(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(int a)
                                  {
                                      M{|RH6006: |}({|RH6006: |}a);
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M(int a)
                                       {
                                           M(a);
                                       }
                                   }
                                   """;

        await VerifyFixAllInOneIterationWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies the example of the requirement: one Fix All application deletes the whitespace in front of an attribute's, a
    /// declaration's, an invocation's, and a keyword's parenthesis
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH6006-003")]
    [Requirement("SHARED-FIX-002")]
    [Requirement("SHARED-WS-001")]
    public async Task SpecExampleTheFixDeletesTheWhitespaceInFrontOfAParenthesis(string endOfLine)
    {
        const string source = """
                              using System;

                              class C
                              {
                                  [Obsolete{|RH6006: |}("old")]
                                  void M{|RH6006: |}(int a)
                                  {
                                      M{|RH6006:  |}({|RH6006: |}a);

                                      var t = typeof{|RH6006: |}(C);
                                  }
                              }
                              """;
        const string fixedSource = """
                                   using System;

                                   class C
                                   {
                                       [Obsolete("old")]
                                       void M(int a)
                                       {
                                           M(a);

                                           var t = typeof(C);
                                       }
                                   }
                                   """;

        await VerifyFixAllInOneIterationWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that one Fix All application corrects several identical calls nested in each other on one line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH6006-003")]
    [Requirement("RH6006-004")]
    [Requirement("SHARED-FIX-002")]
    public async Task FixAllCorrectsNestedCallsOnOneLine(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  int M(int a)
                                  {
                                      return M{|RH6006: |}(M{|RH6006:  |}({|RH6006: |}M{|RH6006: |}(a)));
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       int M(int a)
                                       {
                                           return M(M(M(a)));
                                       }
                                   }
                                   """;

        await VerifyFixAllInOneIterationWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment on one side of a parenthesis neither keeps the whitespace on the other side from being reported
    /// nor withholds the fix, in an interpolated string that spans lines
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH6006-003")]
    [Requirement("RH6006-004")]
    [Requirement("SHARED-WS-002")]
    public async Task CommentOnOneSideOfAParenthesisLeavesTheOtherSideReportedAndFixed(string endOfLine)
    {
        const string source = """"
                              class C
                              {
                                  static int N(int a) => a;

                                  string M(int a) => $"""
                                      {N{|RH6006: |}(/* c */ a)}
                                      {N /* c */ ({|RH6006: |}a)}
                                      """;
                              }
                              """";
        const string fixedSource = """"
                                   class C
                                   {
                                       static int N(int a) => a;

                                       string M(int a) => $"""
                                           {N(/* c */ a)}
                                           {N /* c */ (a)}
                                           """;
                                   }
                                   """";

        await VerifyFixAllInOneIterationWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that a tab in front of a parenthesis is reported and withholds the fix, and that the fix deletes the whole run
    /// once the tab is replaced
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH6006-003")]
    [Requirement("RH6006-004")]
    [Requirement("SHARED-FIX-015")]
    public async Task TabInFrontOfAParenthesisWithholdsTheFixUntilItIsReplaced(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(int a)
                                  {
                                      M{|RH6006:→ |}(a);
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M(int a)
                                       {
                                           M(a);
                                       }
                                   }
                                   """;

        await VerifyNoCodeFixIsOffered(ExpandWhitespaceMarkers(ConvertEndOfLine(source, endOfLine)));
        await VerifyCodeFixWithEndOfLine(source.Replace("→", "    "), fixedSource, endOfLine);
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    int Method(int a, int b)
                                    {
                                        return ({|#0: |}a + ({|#1: |}b));
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     int Method(int a, int b)
                                     {
                                         return (a + (b));
                                     }
                                 }
                                 """;

        // The outer and inner opening parentheses each carry their own trailing whitespace run a few characters
        // apart in the same expression; the fixes only remove their own run, so the batch fixer converges in
        // one pass
        return new FixAllScenario(testData,
                                  fixedData,
                                  Diagnostics(RH6006OpeningParenthesisMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}