using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.LineBreaks;

/// <summary>
/// Full-pipeline tests for the closing parenthesis of an argument list or an attribute argument list written on a line below
/// the token in front of it: the line-break phase joins it onto that token's line, a comment, a directive, or disabled text in
/// the gap keeps it on its own line, and the removed line break counts for the constructs around the list as the line break
/// in front of an argument list does (FMT-BREAK-059)
/// </summary>
[TestClass]
public class ArgumentListClosingParenthesisJoinTests : FormatterTestsBase
{
    #region Methods

    /// <summary>
    /// Wraps the given statements in a method body. Every line that is not empty and does not start with a directive is
    /// indented to the statement column of the method body
    /// </summary>
    /// <param name="statements">The statements, starting at column zero</param>
    /// <returns>The source text</returns>
    private static string InMethod(string statements)
    {
        var lines = statements.Replace("\r\n", "\n")
                              .Split('\n')
                              .Select(line => line.Length == 0 || line.StartsWith('#') ? line : "        " + line);

        return $$"""
                 using System;
                 using System.Collections.Generic;

                 class C
                 {
                     int this[int a, int b] => a + b;

                     int Bar(int a)
                     {
                         return a;
                     }

                     object[] Foo(params object[] values)
                     {
                         return values;
                     }

                     Func<int, int> Mk(int a)
                     {
                         return x => x;
                     }

                     void M(int a, int b, bool c, int v)
                     {
                 {{string.Join("\n", lines)}}
                     }
                 }
                 """;
    }

    #endregion // Methods

    #region Tests

    /// <summary>
    /// Verifies the requirement's first example: in an invocation, an object creation, and a constructor initializer, behind a
    /// single-line and a multi-line list, in an empty list, and behind a last argument with a block body, the closing
    /// parenthesis joins the line of the last argument
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-059")]
    public void RequirementExampleJoinsTheClosingParenthesisOfInvocationsObjectCreationsAndConstructorInitializers()
    {
        const string input = """
                             using System;

                             class C
                             {
                                 C(int a, int b)
                                 {
                                 }

                                 C(int a)
                                     : this(a, 2
                                         )
                                 {
                                 }

                                 void M(int a, int b)
                                 {
                                     Foo(a, b
                                         );
                                     Foo(a,
                                         b
                                         );
                                     Foo(
                                         );
                                     var c = new C(a, b
                                         );
                                     Foo(a,
                                         () =>
                                         {
                                         }
                                         );
                                 }

                                 void Foo(params object[] values)
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                class C
                                {
                                    C(int a, int b)
                                    {
                                    }

                                    C(int a)
                                        : this(a, 2)
                                    {
                                    }

                                    void M(int a, int b)
                                    {
                                        Foo(a, b);
                                        Foo(a,
                                            b);
                                        Foo();

                                        var c = new C(a, b);

                                        Foo(a,
                                            () =>
                                            {
                                            });
                                    }

                                    void Foo(params object[] values)
                                    {
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the requirement's second example: a <c>//</c> or a <c>/* */</c> comment behind the last argument and a directive
    /// in front of the parenthesis keep it on its own line, while a blank line in the gap goes with the join
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-059")]
    public void RequirementExampleCommentAndDirectiveKeepTheLineBreakWhileABlankLineGoesWithTheJoin()
    {
        const string input = """
                             class C
                             {
                                 void M(int a, int b)
                                 {
                                     Foo(a, b // c
                                         );
                                     Foo(a, b /* c */
                                         );
                                     Foo(a,
                                         b

                                         );
                                     Foo(a,
                                         b
                             #pragma warning disable CS0168
                                         );
                             #pragma warning restore CS0168
                                 }

                                 void Foo(params int[] values)
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int a, int b)
                                    {
                                        Foo(a, b // c
                                            );
                                        Foo(a, b /* c */
                                            );
                                        Foo(a,
                                            b);
                                        Foo(a,
                                            b
                                #pragma warning disable CS0168
                                            );
                                #pragma warning restore CS0168
                                    }

                                    void Foo(params int[] values)
                                    {
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the requirement's third example: the closing parenthesis of an attribute argument list, an empty one included,
    /// joins the line of the last argument
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-059")]
    public void RequirementExampleJoinsTheClosingParenthesisOfAttributeArgumentLists()
    {
        const string input = """
                             using System;

                             [AttributeUsage(AttributeTargets.All, AllowMultiple = true
                                 )]
                             class A : Attribute
                             {
                                 public A()
                                 {
                                 }

                                 public A(int a, int b)
                                 {
                                 }
                             }

                             [A(1, 2
                                 )]
                             [A(
                                 )]
                             class C;
                             """;
        const string expected = """
                                using System;

                                [AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
                                class A : Attribute
                                {
                                    public A()
                                    {
                                    }

                                    public A(int a, int b)
                                    {
                                    }
                                }

                                [A(1, 2)]
                                [A()]
                                class C;
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the requirement's fourth example: the closing parenthesis of a primary-constructor base type's argument list,
    /// and one behind an object initializer, a nested multi-line argument list, and a multi-line raw string literal, joins the
    /// line on which the last argument ends
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-059")]
    public void RequirementExampleJoinsBehindAPrimaryConstructorBaseTypeAndMultiLineLastArguments()
    {
        const string input = """"
                             class B(int a);

                             class D(int a) : B(a
                                 )
                             {
                                 public int X { get; set; }

                                 int Bar(int a, int b)
                                 {
                                     return a + b;
                                 }

                                 void M()
                                 {
                                     Foo(new D(1)
                                         {
                                             X = 1
                                         }
                                         );
                                     Foo(Bar(1,
                                             2)
                                         );
                                     Foo("""
                                         x
                                         """
                                         );
                                 }

                                 void Foo(object value)
                                 {
                                 }
                             }
                             """";
        const string expected = """"
                                class B(int a);

                                class D(int a) : B(a)
                                {
                                    public int X { get; set; }

                                    int Bar(int a, int b)
                                    {
                                        return a + b;
                                    }

                                    void M()
                                    {
                                        Foo(new D(1)
                                            {
                                                X = 1
                                            });
                                        Foo(Bar(1,
                                                2));
                                        Foo("""
                                            x
                                            """);
                                    }

                                    void Foo(object value)
                                    {
                                    }
                                }
                                """";

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the requirement's fifth example, the other side: the closing parenthesis of a parenthesized expression is
    /// not an argument list's and keeps its line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-059")]
    public void RequirementExampleParenthesizedExpressionKeepsItsClosingParenthesisOnItsLine()
    {
        const string input = """
                             class C
                             {
                                 int M(int a, int b)
                                 {
                                     var t = (a
                                              + b
                                         );

                                     return t;
                                 }
                             }
                             """;

        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies the requirement's sixth example: an argument that spans lines only because of the line break in front of a nested
    /// argument list's closing parenthesis no longer spans lines once that parenthesis is joined, so the outer list stays on one
    /// line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-059")]
    public void RequirementExampleNestedClosingParenthesisLeavesTheOuterListOnOneLine()
    {
        const string input = """
                             class C
                             {
                                 int Bar(int a)
                                 {
                                     return a;
                                 }

                                 void M()
                                 {
                                     Foo(Bar(1
                                         ), 2);
                                 }

                                 void Foo(params object[] values)
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int Bar(int a)
                                    {
                                        return a;
                                    }

                                    void M()
                                    {
                                        Foo(Bar(1), 2);
                                    }

                                    void Foo(params object[] values)
                                    {
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the requirement's seventh example: inside an interpolation hole, in a bracketed argument list, and in a
    /// conditional expression the removed line break does not count and the construct stays on one line, while a collection
    /// expression still counts it and gets one element per line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-059")]
    public void RequirementExampleRemovedLineBreakCountsAsTheOneInFrontOfAnArgumentList()
    {
        const string input = """
                             class C
                             {
                                 int this[int a, int b] => a + b;

                                 int Bar(int a)
                                 {
                                     return a;
                                 }

                                 void M(bool c)
                                 {
                                     Foo($"{Bar(1
                                         )}", 2);
                                     Baz([Bar(1
                                         )], 2);
                                     var x = this[Bar(1
                                         ),
                                         2];
                                     var y = c ? Bar(1
                                         ) : 2;
                                     int[] z = [Bar(1
                                         ), 2];
                                 }

                                 void Foo(params object[] values)
                                 {
                                 }

                                 void Baz(int[] a, int b)
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int this[int a, int b] => a + b;

                                    int Bar(int a)
                                    {
                                        return a;
                                    }

                                    void M(bool c)
                                    {
                                        Foo($"{Bar(1)}", 2);
                                        Baz([
                                                Bar(1)
                                            ],
                                            2);

                                        var x = this[Bar(1), 2];
                                        var y = c ? Bar(1) : 2;
                                        int[] z = [
                                                      Bar(1),
                                                      2
                                                  ];
                                    }

                                    void Foo(params object[] values)
                                    {
                                    }

                                    void Baz(int[] a, int b)
                                    {
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the closing parenthesis joins the last argument whatever the number of arguments, also when the last argument is written
    /// like an earlier one, and next to the other joins of the phase inside the argument list
    /// </summary>
    /// <param name="input">The statements as written</param>
    /// <param name="expected">The expected statements</param>
    [TestMethod]
    [Requirement("FMT-BREAK-059")]
    [DataRow("Foo(a\n    );", "Foo(a);", DisplayName = "One argument")]
    [DataRow("Foo(1, 2, 3\n    );", "Foo(1, 2, 3);", DisplayName = "Three arguments on one line")]
    [DataRow("Foo(1, 1\n    );", "Foo(1, 1);", DisplayName = "Last argument written like an earlier one")]
    [DataRow("Foo(1,\n    2,\n    3\n    );", "Foo(1,\n    2,\n    3);", DisplayName = "Three arguments, one per line")]
    [DataRow("Foo\n    (a\n    );", "Foo(a);", DisplayName = "Line break in front of the opening parenthesis too")]
    [DataRow("Foo(\n    a, b\n    );", "Foo(a, b);", DisplayName = "Line break behind the opening parenthesis too")]
    [DataRow("Foo(a\n    , b\n    );", "Foo(a,\n    b);", DisplayName = "Comma that starts a line")]
    public void ClosingParenthesisJoinsTheLastArgument(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected));
    }

    /// <summary>
    /// Verifies that the closing parenthesis joins the last argument whatever stands behind the argument list, also next to the joins of the
    /// phase behind it
    /// </summary>
    /// <param name="input">The statements as written</param>
    /// <param name="expected">The expected statements</param>
    [TestMethod]
    [Requirement("FMT-BREAK-059")]
    [DataRow("Foo(a\n    )\n    ;", "Foo(a);", DisplayName = "Semicolon on the next line")]
    [DataRow("var e = Foo(a\n    )[0];", "var e = Foo(a)[0];", DisplayName = "Element access behind the parenthesis")]
    [DataRow("var e = Foo(a\n    )\n    [0];", "var e = Foo(a)[0];", DisplayName = "Element access on the next line")]
    [DataRow("var f = Foo(a\n    )!;", "var f = Foo(a)!;", DisplayName = "Null-forgiving operator behind the parenthesis")]
    [DataRow("var g = Mk(1\n    )(2);", "var g = Mk(1)(2);", DisplayName = "Invocation of the result")]
    [DataRow("var g = Mk(1\n    )\n    (2\n    );", "var g = Mk(1)(2);", DisplayName = "Invocation of the result on the next line")]
    public void ClosingParenthesisJoinsTheLastArgumentInFrontOfOtherCode(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected));
    }

    /// <summary>
    /// Verifies that the line break the join removes does not count for the construct around the argument list, at every depth
    /// of nested argument lists, in front of an operator of a conditional's condition, inside an array initializer, inside an
    /// interpolation hole, and in front of the links of a chain
    /// </summary>
    /// <param name="input">The statements as written</param>
    /// <param name="expected">The expected statements</param>
    [TestMethod]
    [Requirement("FMT-BREAK-059")]
    [DataRow("var l = Foo(Bar(Bar(1\n    )), 2);", "var l = Foo(Bar(Bar(1)), 2);", DisplayName = "Two levels deep")]
    [DataRow("var l = Foo(Bar(Bar(1\n    )\n    ), 2);", "var l = Foo(Bar(Bar(1)), 2);", DisplayName = "Two levels deep, both parentheses on their own lines")]
    [DataRow("Foo(Bar(1\n    ), $\"{Bar(2\n    )}\");", "Foo(Bar(1), $\"{Bar(2)}\");", DisplayName = "Direct element and interpolation hole in one list")]
    [DataRow("var j = Bar(1\n    ) > 0 ? true : false;", "var j = Bar(1) > 0 ? true : false;", DisplayName = "Condition of a conditional expression")]
    [DataRow("var k = new[] { Bar(1\n    ), 2 };", "var k = new[] { Bar(1), 2 };", DisplayName = "Element of an array initializer")]
    [DataRow("var i = Bar(1\n    ).ToString().Length;", "var i = Bar(1).ToString().Length;", DisplayName = "Root of a chain")]
    public void RemovedLineBreakDoesNotCountForTheConstructAround(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected));
    }

    /// <summary>
    /// Verifies that the parenthesis joins the root of a chain whose further links stay wrapped, and that the chain is laid out
    /// as the chain written with the parenthesis joined
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-059")]
    public void ClosingParenthesisJoinsTheRootOfAWrappedChain()
    {
        var input = InMethod("""
                             var o = Foo(a
                                 )
                                 .ToString()
                                 .Length;
                             """);
        var expected = InMethod("""
                                var o = Foo(a).ToString()
                                              .Length;
                                """);

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the line break the join removes in a <c>with(…)</c> element still counts for the collection expression
    /// around it, which gets one element per line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-059")]
    [Requirement("FMT-BREAK-022")]
    public void WithElementJoinsWhileTheCollectionExpressionKeepsOneElementPerLine()
    {
        var input = InMethod("""
                             List<int> n = [with(a
                                 ), 1];
                             """);
        var expected = InMethod("""
                                List<int> n = [
                                                  with(a),
                                                  1
                                              ];
                                """);

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the parenthesis joins the line on which a last argument with a block body, a switch expression, or a
    /// multi-line verbatim string ends
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-059")]
    public void ClosingParenthesisJoinsTheLineOnWhichAMultiLineLastArgumentEnds()
    {
        var input = InMethod("""
                             Foo(a, delegate
                                 {
                                     return 1;
                                 }
                                 );
                             Foo(a, v switch
                                 {
                                     1 => 2,
                                     _ => 3
                                 }
                                 );
                             Foo(a, @"x
                             y"
                                 );
                             """);
        var expected = InMethod("""
                                Foo(a,
                                    delegate
                                    {
                                        return 1;
                                    });
                                Foo(a,
                                    v switch
                                    {
                                        1 => 2,
                                        _ => 3
                                    });
                                Foo(a,
                                    @"x
                                y");
                                """);

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a comment or a directive inside the last argument is not in the gap in front of the parenthesis and does
    /// not keep it on its own line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-059")]
    public void CommentOrDirectiveInsideTheLastArgumentDoesNotKeepTheParenthesisOnItsOwnLine()
    {
        var input = InMethod("""
                             Foo(a, () =>
                             {
                                 // c
                                 Foo(b);
                             }
                             );
                             Foo(a, () =>
                             {
                             #pragma warning disable CS0168
                                 Foo(b);
                             #pragma warning restore CS0168
                             }
                             );
                             """);
        var expected = InMethod("""
                                Foo(a,
                                    () =>
                                    {
                                        // c
                                        Foo(b);
                                    });
                                Foo(a,
                                    () =>
                                    {
                                #pragma warning disable CS0168
                                        Foo(b);
                                #pragma warning restore CS0168
                                    });
                                """);

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a block comment on a line of its own in front of the parenthesis, and one in front of the parenthesis on
    /// its line, keep the parenthesis on its own line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-059")]
    public void BlockCommentInTheGapKeepsTheParenthesisOnItsOwnLine()
    {
        var input = InMethod("""
                             Foo(a,
                                 b
                                 /* c */
                                 );
                             Foo(a,
                                 b
                                 /* c */ );
                             """);
        var expected = InMethod("""
                                Foo(a,
                                    b

                                    /* c */
                                    );
                                Foo(a,
                                    b
                                    /* c */ );
                                """);

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a <c>/** */</c> comment behind the last argument or on a line of its own in front of the parenthesis keeps
    /// the parenthesis on its own line, whether documentation comments are parsed or not
    /// </summary>
    /// <param name="documentationMode">The documentation mode of the parse</param>
    [TestMethod]
    [Requirement("FMT-BREAK-059")]
    [DataRow(DocumentationMode.Parse, DisplayName = "Parse")]
    [DataRow(DocumentationMode.None, DisplayName = "None")]
    public void MultiLineDocumentationCommentInTheGapKeepsTheParenthesisOnItsOwnLine(DocumentationMode documentationMode)
    {
        var input = InMethod("""
                             Foo(a, b /** c */
                                 );
                             Foo(a, b
                                 /** c */
                                 );
                             """);
        var expected = InMethod("""
                                Foo(a, b /** c */
                                    );
                                Foo(a, b

                                    /** c */
                                    );
                                """);

        AssertRuleResult(input, expected, CSharpParseOptions.Default.WithDocumentationMode(documentationMode));
    }

    /// <summary>
    /// Verifies that disabled text in the gap in front of the parenthesis keeps it on its own line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-059")]
    public void DisabledTextInTheGapKeepsTheParenthesisOnItsOwnLine()
    {
        var input = InMethod("""
                             Foo(a
                             #if X
                                 , b
                             #endif
                                 );
                             """);

        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that the closing parenthesis of an attribute argument list joins on every attribute target, of an implicit
    /// object creation and a base constructor initializer joins too, and that a nested closing parenthesis joined inside an
    /// attribute argument and inside a parameter's attribute leaves the lists around them on one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-059")]
    public void ClosingParenthesisJoinsOnEveryAttributeTargetAndArgumentListOwner()
    {
        const string input = """
                             using System;

                             [assembly: CLSCompliant(false
                                 )]

                             class A : Attribute
                             {
                                 public A(params object[] a)
                                 {
                                 }
                             }

                             class B
                             {
                                 public B(int a)
                                 {
                                 }
                             }

                             [A(1
                                 )]
                             class D : B
                             {
                                 public D()
                                     : base(1
                                         )
                                 {
                                 }

                                 [A(nameof(M
                                     ), 2)]
                                 [return: A(3
                                     )]
                                 int M([A(4
                                     )] int a, int b)
                                 {
                                     B c = new(a
                                         );
                                     Func<int, int> f = [A(5
                                         )] (int x) => x;

                                     return a;
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                [assembly: CLSCompliant(false)]

                                class A : Attribute
                                {
                                    public A(params object[] a)
                                    {
                                    }
                                }

                                class B
                                {
                                    public B(int a)
                                    {
                                    }
                                }

                                [A(1)]
                                class D : B
                                {
                                    public D()
                                        : base(1)
                                    {
                                    }

                                    [A(nameof(M), 2)]
                                    [return: A(3)]
                                    int M([A(4)] int a, int b)
                                    {
                                        B c = new(a);
                                        Func<int, int> f = [A(5)] (int x) => x;

                                        return a;
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    #endregion // Tests
}