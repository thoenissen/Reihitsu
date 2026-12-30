using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.LineBreaks;

/// <summary>
/// Full-pipeline tests for the line-break requirements whose specified examples no other test
/// asserts as exact output
/// </summary>
[TestClass]
public class LineBreakRequirementTests : FormatterTestsBase
{
    #region Tests

    /// <summary>
    /// Verifies that a comment, a directive, and disabled text in a join gap each keep the
    /// wrapped arguments as written
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-001")]
    public void CommentDirectiveAndDisabledTextInJoinGapKeepTheWrap()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                     Foo(out /* why */
                                         var value);
                                     Foo(a, // first
                                         b);
                                     Foo(a,
                             #if X
                                         b);
                             #else
                                         c);
                             #endif
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that a comment between a declaration and its opening brace stays in place while
    /// the brace starts the next line, and that a comment behind an opening brace stays on the
    /// brace's line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-003")]
    public void CommentsBeforeAndBehindOpeningBraceStayInPlace()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M() /* c */ {
                                     Foo();
                                 }

                                 void O() { /* c */ }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M() /* c */
                                    {
                                        Foo();
                                    }

                                    void O()
                                    { /* c */
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a single-line comment behind an opening brace stays on the brace's line
    /// when the brace moves onto its own line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-003")]
    public void LineCommentBehindOpeningBraceMovesWithTheBrace()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M() { // c
                                     Foo();
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M()
                                    { // c
                                        Foo();
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that statements sharing a line are split, that a comment trailing the previous
    /// statement stays on its line, and that a statement behind an empty one starts its own line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-006")]
    public void StatementsSharingALineAreSplitAlsoBehindAnEmptyStatement()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                     Foo(); Qux();
                                     Bar(); /* d */ Baz();
                                     ; Foo();
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M()
                                    {
                                        Foo();
                                        Qux();
                                        Bar(); /* d */
                                        Baz();
                                        ;
                                        Foo();
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the FMT-BREAK-006 example for top-level statements: statements sharing a line are split, a comment
    /// trailing the previous one stays on its line, and a statement behind an empty one starts its own line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-006")]
    public void SpecExampleTopLevelStatementsSharingALineAreSplit()
    {
        // Arrange
        const string input = """
                             using System;

                             Console.WriteLine("a"); Console.WriteLine("b");
                             Console.WriteLine("c"); /* d */ Console.WriteLine("e");
                             ; Console.WriteLine("f");
                             """;
        const string expected = """
                                using System;

                                Console.WriteLine("a");
                                Console.WriteLine("b");
                                Console.WriteLine("c"); /* d */
                                Console.WriteLine("e");
                                ;
                                Console.WriteLine("f");
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the braces of a switch statement, of a switch section's block, and of a
    /// switch expression start their own lines
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-008")]
    public void SwitchStatementSectionBlockAndSwitchExpressionBracesStartTheirOwnLines()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int M(int a)
                                 {
                                     switch (a) {
                                         case 1: { Foo(); break; }
                                     }

                                     return a switch { _ => 3 };
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int M(int a)
                                    {
                                        switch (a)
                                        {
                                            case 1:
                                                {
                                                    Foo();

                                                    break;
                                                }
                                        }

                                        return a switch
                                               {
                                                   _ => 3
                                               };
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the semicolons of a field, an event field, a property with an initializer,
    /// and a delegate are joined onto the line that ends the declaration
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-009")]
    public void DeclarationSemicolonsJoinTheDeclarationLine()
    {
        // Arrange
        const string input = """
                             using System;

                             class C
                             {
                                 int _a
                                     ;
                                 event Action E
                                     ;
                                 int P { get; set; }
                                     = 5
                                     ;
                             }
                             delegate void D()
                                 ;
                             """;
        const string expected = """
                                using System;

                                class C
                                {
                                    int _a;

                                    event Action E;

                                    int P { get; set; } = 5;
                                }

                                delegate void D();
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a comment in front of a declaration semicolon is refused, so the join never
    /// meets it, and the input is returned unchanged
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-009")]
    [Requirement("FMT-UNSUP-017")]
    public void DeclarationSemicolonAfterCommentIsRefused()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int P => 1 // c
                                     ;
                             }
                             """;

        // Act & Assert
        AssertUnsupportedFor(DeclarationSemicolonCommentReason, input, "// c");
    }

    /// <summary>
    /// Verifies that a directive in front of a declaration semicolon keeps the semicolon on its
    /// own line, because the join would cross the directive
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-001")]
    [Requirement("FMT-BREAK-009")]
    public void DeclarationSemicolonAfterDirectiveIsNotJoined()
    {
        // Arrange
        const string input = """
                             using System;

                             class C
                             {
                                 event Action E
                             #if X
                             #endif
                                     ;
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that a constructor initializer sharing the parameter list's line moves onto its
    /// own line, and that one already on its own line is kept
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-010")]
    public void ConstructorInitializerStartsItsOwnLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 C(int a)
                                     : base(a)
                                 {
                                 }

                                 C() : this(1)
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    C(int a)
                                        : base(a)
                                    {
                                    }

                                    C()
                                        : this(1)
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the opening parenthesis, the commas, and the closing parenthesis of a
    /// parameter list are moved onto the lines of the declaration and of the parameters
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-011")]
    public void ParameterListDelimitersHugTheDeclarationAndParameters()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M
                                     (int a
                                      , int b)
                                 {
                                 }

                                 void N(int a, int b
                                     )
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int a,
                                           int b)
                                    {
                                    }

                                    void N(int a, int b)
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example: attribute argument, parameter, and argument lists whose elements start on
    /// different lines become one element per line with the first element on the opening line, while a list wrapped only
    /// behind its opening parenthesis is joined and a one-line list stays on one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-012")]
    public void WrappedListsBecomeOneElementPerLine()
    {
        // Arrange
        const string input = """
                             [Bar(
                                 1,
                                 2)]
                             class C
                             {
                                 void M(int a, int b,
                                        int c)
                                 {
                                     Foo(a, b,
                                         c);
                                     Foo(
                                         a,
                                         b);
                                     Foo(
                                         a, b);
                                     Foo(a, b, c);
                                 }
                             }
                             """;
        const string expected = """
                                [Bar(1,
                                     2)]
                                class C
                                {
                                    void M(int a,
                                           int b,
                                           int c)
                                    {
                                        Foo(a,
                                            b,
                                            c);
                                        Foo(a,
                                            b);
                                        Foo(a, b);
                                        Foo(a, b, c);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a variable value wrapped after <c>=</c>, an assignment wrapped before
    /// <c>=</c>, and a raw string literal wrapped after <c>=</c> start on the operator's line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-016")]
    public void AssignmentTargetOperatorAndValueAreJoined()
    {
        // Arrange
        const string input = """"
                             class C
                             {
                                 void M()
                                 {
                                     var x =
                                         Foo();
                                     x
                                         = Bar();

                                     var w =
                                         """
                                         a
                                         """;
                                 }
                             }
                             """";
        const string expected = """"
                                class C
                                {
                                    void M()
                                    {
                                        var x = Foo();
                                        x = Bar();

                                        var w = """
                                                a
                                                """;
                                    }
                                }
                                """";

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a wrap before and a wrap after the <c>=</c> of an enum member's value are both
    /// joined, so the operator and the value stay on the member's line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-016")]
    public void EnumMemberWrapBeforeEqualsAndWrapAfterEqualsAreJoined()
    {
        // Arrange
        const string input = """
                             enum E
                             {
                                 A
                                     = 1,
                                 B =
                                     2,
                                 C = 3
                             }
                             """;
        const string expected = """
                                enum E
                                {
                                    A = 1,
                                    B = 2,
                                    C = 3
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a binary operator ending a line moves to the start of the continuation line,
    /// and that an operator already starting it is kept
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-017")]
    public void BinaryOperatorMovesToTheStartOfTheContinuationLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                     var x = a &&
                                             b;
                                     var z = a + b
                                             + c * d;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M()
                                    {
                                        var x = a
                                                && b;
                                        var z = a + b
                                                + c * d;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a binary expression written on one line is never wrapped
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-017")]
    public void BinaryExpressionOnOneLineIsNotWrapped()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 bool M(bool a, bool b, int c, int d)
                                 {
                                     return a && b || c + d * c > d - c;
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that collection, object, and anonymous-object initializers are laid out over
    /// several lines while an array initializer keeps the author's one-line layout
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-021")]
    public void ObjectInitializersAreExpandedAndArrayInitializersKeepTheirLayout()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                     var a = new List<int> { 1, 2 };
                                     var b = new Foo { A = 1 };
                                     var d = new { A = 1 };
                                     var c = new int[] { 1, 2, 3 };
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M()
                                    {
                                        var a = new List<int>
                                                {
                                                    1,
                                                    2
                                                };
                                        var b = new Foo
                                                {
                                                    A = 1
                                                };
                                        var d = new
                                                {
                                                    A = 1
                                                };
                                        var c = new int[] { 1, 2, 3 };
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a one-line collection expression stays on one line, while a wrapped
    /// collection expression and a wrapped property pattern put every element on its own line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-022")]
    public void WrappedCollectionExpressionAndPropertyPatternGetOneElementPerLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 bool M(object o)
                                 {
                                     int[] e = [1, 2, 3];
                                     int[] f = [1,
                                                2];

                                     return o is Point { X: 1,
                                                         Y: 2 } or null;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    bool M(object o)
                                    {
                                        int[] e = [1, 2, 3];
                                        int[] f = [
                                                      1,
                                                      2
                                                  ];

                                        return o is Point
                                                 {
                                                     X: 1,
                                                     Y: 2
                                                 }
                                                 or null;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that every <c>where</c> clause of a type, a method, and an interface member
    /// without a body starts its own line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-023")]
    public void GenericConstraintsOfTypesMethodsAndBodilessMembersStartTheirOwnLines()
    {
        // Arrange
        const string input = """
                             class C<T> where T : class, new()
                             {
                                 void M<U, V>() where U : class where V : struct
                                 {
                                 }
                             }

                             interface I
                             {
                                 void M<T>() where T : class;
                             }
                             """;
        const string expected = """
                                class C<T>
                                    where T : class, new()
                                {
                                    void M<U, V>()
                                        where U : class
                                        where V : struct
                                    {
                                    }
                                }

                                interface I
                                {
                                    void M<T>()
                                        where T : class;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the <c>where</c> clauses of a delegate, a local function, and a bodiless
    /// partial method start their own lines
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-023")]
    public void GenericConstraintsOfDelegatesLocalFunctionsAndPartialMethodsStartTheirOwnLines()
    {
        // Arrange
        const string input = """
                             delegate void D<T>() where T : class;

                             partial class C
                             {
                                 void M()
                                 {
                                     void L<T>() where T : struct
                                     {
                                     }

                                     L<int>();
                                 }

                                 partial void P<T>() where T : class;
                             }
                             """;
        const string expected = """
                                delegate void D<T>()
                                    where T : class;

                                partial class C
                                {
                                    void M()
                                    {
                                        void L<T>()
                                            where T : struct
                                        {
                                        }

                                        L<int>();
                                    }

                                    partial void P<T>()
                                        where T : class;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the arrow and the expression start of expression-bodied properties and of an
    /// expression-bodied indexer are joined onto the declaration line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-026")]
    public void ExpressionBodiedPropertiesAndIndexersAreJoinedWithTheirArrow()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int S
                                     => 5;

                                 int T =>
                                     5;

                                 int this[int i]
                                     => i;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int S => 5;

                                    int T => 5;

                                    int this[int i] => i;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example: a <c>case</c> label introduces its pattern and the patterns behind its <c>and</c> and
    /// <c>not</c>, so the brace there stays on the line it is written on, while the pattern behind the <c>is</c> of a <c>when</c>
    /// clause and a subpattern are not introduced by the label, so their brace starts its own line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-022")]
    public void SpecExampleCaseLabelIntroducesItsPatternThroughCombinatorsAndNot()
    {
        // Arrange
        const string input = """
                             class P
                             {
                                 public int A { get; set; }

                                 public P B { get; set; }
                             }

                             class C
                             {
                                 void M(object o)
                                 {
                                     switch (o)
                                     {
                                         case P and {
                                         A: 1
                                         }:
                                             break;

                                         case not {
                                         A: 2
                                         }:
                                             break;

                                         case P p when p.B is not {
                                         A: 3
                                         }:
                                             break;

                                         case P { B: not {
                                         A: 4
                                         } }:
                                             break;
                                     }
                                 }
                             }
                             """;
        const string expected = """
                                class P
                                {
                                    public int A { get; set; }

                                    public P B { get; set; }
                                }

                                class C
                                {
                                    void M(object o)
                                    {
                                        switch (o)
                                        {
                                            case P
                                                 and {
                                                     A: 1
                                                 }:
                                                break;

                                            case not {
                                                     A: 2
                                                 }:
                                                break;

                                            case P p when p.B is not
                                                              {
                                                                  A: 3
                                                              }:
                                                break;

                                            case P {
                                                     B: not
                                                     {
                                                         A: 4
                                                     }
                                                 }:
                                                break;
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example: a conditional expression written on one line whose branch this phase lays
    /// out over several lines puts <c>?</c> and <c>:</c> at the start of their own lines, while a conditional expression
    /// whose branch a join returns to one line stays on one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-018")]
    public void SpecExampleConditionalWithBranchLaidOutOverSeveralLinesGetsOneBranchPerLine()
    {
        // Arrange
        const string input = """
                             using System;

                             class D
                             {
                                 public int X { get; set; }
                             }

                             class C
                             {
                                 void M(int i, bool b)
                                 {
                                     var t = i > 0 ? new D { X = 1 } : null;
                                     Func<int> f = b ? () => { return 1; } : null;
                                     Func<int, int> g = b ? x
                                         => x : null;
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                class D
                                {
                                    public int X { get; set; }
                                }

                                class C
                                {
                                    void M(int i, bool b)
                                    {
                                        var t = i > 0
                                                    ? new D
                                                      {
                                                          X = 1
                                                      }
                                                    : null;
                                        Func<int> f = b
                                                          ? () =>
                                                            {
                                                                return 1;
                                                            }
                                                          : null;
                                        Func<int, int> g = b ? x => x : null;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a conditional expression written on one line whose branch is a list pattern written over several
    /// lines only at a gap this phase joins puts <c>?</c> and <c>:</c> at the start of their own lines, because the
    /// list pattern keeps one element per line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-018")]
    public void ConditionalWithListPatternBranchWrappedAtJoinedGapGetsOneBranchPerLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 bool M(object[] o, bool b)
                                 {
                                     var t = b ? o is [not
                                         null] : false;

                                     return t;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    bool M(object[] o, bool b)
                                    {
                                        var t = b
                                                    ? o is [
                                                               not null
                                                           ]
                                                    : false;

                                        return t;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example: a collection initializer and an object initializer assigned inside an
    /// object initializer and written on one line keep their opening brace on the <c>=</c> line and put their
    /// elements and their closing brace on lines of their own
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-021")]
    public void SpecExampleInitializersAssignedInsideAnObjectInitializerAreLaidOutOverSeveralLines()
    {
        // Arrange
        const string input = """
                             using System.Collections.Generic;

                             class D
                             {
                                 public int X { get; set; }
                             }

                             class C
                             {
                                 public List<int> L { get; } = new List<int>();

                                 public D Inner { get; } = new D();

                                 void M()
                                 {
                                     var o = new C
                                             {
                                                 L = { 1, 2 },
                                                 Inner = { X = 1 }
                                             };
                                 }
                             }
                             """;
        const string expected = """
                                using System.Collections.Generic;

                                class D
                                {
                                    public int X { get; set; }
                                }

                                class C
                                {
                                    public List<int> L { get; } = new List<int>();

                                    public D Inner { get; } = new D();

                                    void M()
                                    {
                                        var o = new C
                                                {
                                                    L = {
                                                            1,
                                                            2
                                                        },
                                                    Inner = {
                                                                X = 1
                                                            }
                                                };
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example: a collection expression and a list pattern written over several lines
    /// only at a gap this phase joins keep one element per line with the join made inside the element, while a
    /// collection expression written on one line stays on one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-022")]
    public void SpecExampleCollectionWrappedOnlyAtAJoinedGapKeepsOneElementPerLine()
    {
        // Arrange
        const string input = """
                             using System;

                             class C
                             {
                                 void M(object[] o, int x, int y, C e)
                                 {
                                     Func<int, int>[] a = [x
                                         => x];
                                     Func<int, int>[] b = [x => x];
                                     var c = o is [not
                                         null];
                                     int[] d = [x
                                         += 1, y];
                                     int[] f = [Ov(out
                                         var z), y];
                                     int[] g = [e.
                                         B, y];
                                 }

                                 int B => 0;

                                 int Ov(out int v)
                                 {
                                     v = 0;

                                     return v;
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                class C
                                {
                                    void M(object[] o, int x, int y, C e)
                                    {
                                        Func<int, int>[] a = [
                                                                 x => x
                                                             ];
                                        Func<int, int>[] b = [x => x];
                                        var c = o is [
                                                         not null
                                                     ];
                                        int[] d = [
                                                      x += 1,
                                                      y
                                                  ];
                                        int[] f = [
                                                      Ov(out var z),
                                                      y
                                                  ];
                                        int[] g = [
                                                      e.B,
                                                      y
                                                  ];
                                    }

                                    int B => 0;

                                    int Ov(out int v)
                                    {
                                        v = 0;

                                        return v;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a collection expression and a list pattern written over several lines only at a gap behind
    /// a cast, <c>is</c>, <c>new</c>, a prefix operator, a lambda modifier, or a relational pattern's operator keep
    /// one element per line with the join made inside the element
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-022")]
    public void CollectionWrappedOnlyAtFurtherJoinedGapsKeepsOneElementPerLine()
    {
        // Arrange
        const string input = """
                             using System;

                             class D
                             {
                                 public int X { get; set; }
                             }

                             class C
                             {
                                 void M(object p, int x, int y, bool b, int[] q)
                                 {
                                     object[] c = [(object)
                                         x, y];
                                     bool[] i = [p is
                                         string, b];
                                     D[] n = [new
                                         D(), null];
                                     int[] u = [-
                                         x, y];
                                     Func<int, int>[] s = [static
                                         v => v, null];
                                     var r = q is [>
                                         1, 2];
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                class D
                                {
                                    public int X { get; set; }
                                }

                                class C
                                {
                                    void M(object p, int x, int y, bool b, int[] q)
                                    {
                                        object[] c = [
                                                         (object)x,
                                                         y
                                                     ];
                                        bool[] i = [
                                                       p is string,
                                                       b
                                                   ];
                                        D[] n = [
                                                    new D(),
                                                    null
                                                ];
                                        int[] u = [
                                                      -x,
                                                      y
                                                  ];
                                        Func<int, int>[] s = [
                                                                 static v => v,
                                                                 null
                                                             ];
                                        var r = q is [
                                                         > 1,
                                                         2
                                                     ];
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a collection expression written over several lines only behind the dot of a member access whose name is
    /// invoked keeps one element per line with the member access joined inside the element
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-022")]
    public void CollectionWrappedOnlyBehindTheDotOfAnInvokedMemberKeepsOneElementPerLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int x, int y)
                                 {
                                     int[] d = [x.
                                         GetHashCode(), y];
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int x, int y)
                                    {
                                        int[] d = [
                                                      x.GetHashCode(),
                                                      y
                                                  ];
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an array initializer written over several lines only in front of the operator of an assignment inside an
    /// element is judged once the assignment is joined, and stays on one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-046")]
    public void ArrayInitializerWrappedOnlyInFrontOfAnAssignmentOperatorStaysOnOneLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int x, int y)
                                 {
                                     var b = new[] { x
                                         += 1, y };
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int x, int y)
                                    {
                                        var b = new[] { x += 1, y };
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example: a collection expression and a complex element initializer written on
    /// one line get one element per line when this phase lays out one of their elements over several lines
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-022")]
    public void SpecExampleElementLaidOutOverSeveralLinesWrapsItsCollection()
    {
        // Arrange
        const string input = """
                             using System;
                             using System.Collections.Generic;

                             class D
                             {
                                 public int X { get; set; }
                             }

                             class C
                             {
                                 void M()
                                 {
                                     D[] d = [new D { X = 1 }];
                                     Func<int>[] f = [() => { return 1; }];
                                     var g = new Dictionary<string, D> { { "a", new D { X = 1 } } };
                                 }
                             }
                             """;
        const string expected = """
                                using System;
                                using System.Collections.Generic;

                                class D
                                {
                                    public int X { get; set; }
                                }

                                class C
                                {
                                    void M()
                                    {
                                        D[] d = [
                                                    new D
                                                    {
                                                        X = 1
                                                    }
                                                ];
                                        Func<int>[] f = [
                                                            () =>
                                                            {
                                                                return 1;
                                                            }
                                                        ];
                                        var g = new Dictionary<string, D>
                                                {
                                                    {
                                                        "a",
                                                        new D
                                                        {
                                                            X = 1
                                                        }
                                                    }
                                                };
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an argument list and a conditional expression around a declaration expression whose type and
    /// designation are joined are judged as the line they become
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-056")]
    public void ListAndConditionalAroundJoinedDeclarationExpressionAreJudgedAsTheLineTheyBecome()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(bool b)
                                 {
                                     var j = N(Ov(out int
                                         z), 2);
                                     var k = b ? Ov(out int
                                         w) : 0;
                                 }

                                 int N(int a, int c)
                                 {
                                     return a;
                                 }

                                 int Ov(out int v)
                                 {
                                     v = 0;

                                     return v;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(bool b)
                                    {
                                        var j = N(Ov(out int z), 2);
                                        var k = b ? Ov(out int w) : 0;
                                    }

                                    int N(int a, int c)
                                    {
                                        return a;
                                    }

                                    int Ov(out int v)
                                    {
                                        v = 0;

                                        return v;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    #endregion // Tests
}