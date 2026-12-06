using System.Linq;

using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.LineBreaks;

/// <summary>
/// Full-pipeline tests for a collection expression, a list pattern, a property pattern clause, a positional pattern clause, a
/// parenthesized pattern, and a complex element initializer whose only line break stands between the type of a declaration
/// inside it and the name it declares: the construct is judged on the lines it is written on and gets one element per line,
/// while the join is made inside its element, each under LF and CRLF line endings and on a second pass
/// </summary>
[TestClass]
public class JoinedDeclarationInsideWrappedConstructTests : FormatterTestsBase
{
    #region Tests

    /// <summary>
    /// Verifies the specification example: a collection expression whose only line break stands between the type and the
    /// designation of an <c>out</c> argument, and a list pattern whose only line break stands between <c>var</c> and its
    /// designation, get one element per line, and the type and the name are joined inside the element
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-022")]
    [Requirement("FMT-BREAK-056")]
    public void SpecExampleCollectionExpressionAndListPatternWrappedOnlyBetweenTheTypeAndTheNameOfADeclarationGetOneElementPerLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 static int Ov(out int v)
                                 {
                                     v = 1;

                                     return v;
                                 }

                                 void M(int[] q)
                                 {
                                     int[] a = [Ov(out int
                                         z), 2];
                                     bool r = q is [var
                                         y, 2];
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    static int Ov(out int v)
                                    {
                                        v = 1;

                                        return v;
                                    }

                                    void M(int[] q)
                                    {
                                        int[] a = [
                                                      Ov(out int z),
                                                      2
                                                  ];
                                        bool r = q is [
                                                          var y,
                                                          2
                                                      ];
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a collection expression whose only line break stands between <c>var</c> and the designation of an
    /// <c>out</c> argument gets one element per line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-022")]
    [Requirement("FMT-BREAK-056")]
    public void CollectionExpressionWrappedOnlyBetweenVarAndTheDesignationOfAnOutArgumentGetsOneElementPerLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 static int Ov(out int v)
                                 {
                                     v = 1;

                                     return v;
                                 }

                                 void M()
                                 {
                                     int[] a = [Ov(out var
                                         z), 2];
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    static int Ov(out int v)
                                    {
                                        v = 1;

                                        return v;
                                    }

                                    void M()
                                    {
                                        int[] a = [
                                                      Ov(out var z),
                                                      2
                                                  ];
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a collection expression whose only line break stands between the type of a declaration pattern, or the
    /// <c>var</c> of a <c>var</c> pattern, and its designation inside an element gets one element per line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-022")]
    [Requirement("FMT-BREAK-056")]
    public void CollectionExpressionWrappedOnlyInADeclarationPatternOrAVarPatternOfAnElementGetsOneElementPerLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(object o)
                                 {
                                     bool[] a = [o is int
                                         i, true];
                                     bool[] b = [o is var
                                         v, true];
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(object o)
                                    {
                                        bool[] a = [
                                                       o is int i,
                                                       true
                                                   ];
                                        bool[] b = [
                                                       o is var v,
                                                       true
                                                   ];
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a collection expression whose only line break stands between the type and the name of a typed range
    /// variable in a spread query gets one element per line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-022")]
    [Requirement("FMT-BREAK-056")]
    public void CollectionExpressionWrappedOnlyInATypedRangeVariableOfASpreadQueryGetsOneElementPerLine()
    {
        // Arrange
        const string input = """
                             using System.Linq;

                             class C
                             {
                                 void M(int[] xs)
                                 {
                                     int[] a = [.. from int
                                         y in xs select y, 2];
                                 }
                             }
                             """;
        const string expected = """
                                using System.Linq;

                                class C
                                {
                                    void M(int[] xs)
                                    {
                                        int[] a = [
                                                      .. from int y in xs select y,
                                                      2
                                                  ];
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a collection expression in an argument of an element of another collection expression, wrapped only
    /// between the type and the designation of an <c>out</c> argument, gives both collection expressions one element per
    /// line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-022")]
    [Requirement("FMT-BREAK-056")]
    public void NestedCollectionExpressionsWrappedOnlyInADeclarationOfTheInnerOneGetOneElementPerLineBoth()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 static int Ov(out int v)
                                 {
                                     v = 1;

                                     return v;
                                 }

                                 static int N(int[] a)
                                 {
                                     return a[0];
                                 }

                                 void M()
                                 {
                                     int[] a = [N([Ov(out int
                                         z), 2]), 3];
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    static int Ov(out int v)
                                    {
                                        v = 1;

                                        return v;
                                    }

                                    static int N(int[] a)
                                    {
                                        return a[0];
                                    }

                                    void M()
                                    {
                                        int[] a = [
                                                      N([
                                                            Ov(out int z),
                                                            2
                                                        ]),
                                                      3
                                                  ];
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a collection expression that is the only argument of a call, wrapped only between the type and the
    /// designation of an <c>out</c> argument, gets one element per line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-022")]
    [Requirement("FMT-BREAK-056")]
    public void CollectionExpressionAsTheOnlyArgumentWrappedOnlyInADeclarationGetsOneElementPerLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 static int Ov(out int v)
                                 {
                                     v = 1;

                                     return v;
                                 }

                                 static int N(int[] a)
                                 {
                                     return a[0];
                                 }

                                 void M()
                                 {
                                     int a = N([Ov(out int
                                         z), 2]);
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    static int Ov(out int v)
                                    {
                                        v = 1;

                                        return v;
                                    }

                                    static int N(int[] a)
                                    {
                                        return a[0];
                                    }

                                    void M()
                                    {
                                        int a = N([
                                                      Ov(out int z),
                                                      2
                                                  ]);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a collection expression in front of a second argument, wrapped only between the type and the
    /// designation of an <c>out</c> argument, gets one element per line, and the argument list then gets one argument per
    /// line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-022")]
    [Requirement("FMT-BREAK-056")]
    [Requirement("FMT-BREAK-013")]
    public void CollectionExpressionNextToASecondArgumentWrappedOnlyInADeclarationGetsOneElementPerLineAndSplitsTheArguments()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 static int Ov(out int v)
                                 {
                                     v = 1;

                                     return v;
                                 }

                                 static int N2(int[] a, int b)
                                 {
                                     return b;
                                 }

                                 void M()
                                 {
                                     int a = N2([Ov(out int
                                         z), 2], 3);
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    static int Ov(out int v)
                                    {
                                        v = 1;

                                        return v;
                                    }

                                    static int N2(int[] a, int b)
                                    {
                                        return b;
                                    }

                                    void M()
                                    {
                                        int a = N2([
                                                       Ov(out int z),
                                                       2
                                                   ],
                                                   3);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a collection expression in a branch of a conditional expression, wrapped only between the type and the
    /// designation of an <c>out</c> argument, gets one element per line, and the conditional then gets one branch per line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-022")]
    [Requirement("FMT-BREAK-056")]
    [Requirement("FMT-BREAK-018")]
    public void ConditionalAroundACollectionExpressionWrappedOnlyInADeclarationGetsOneBranchPerLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 static int Ov(out int v)
                                 {
                                     v = 1;

                                     return v;
                                 }

                                 void M(bool b)
                                 {
                                     int[] a = b ? [Ov(out int
                                         z), 2] : [];
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    static int Ov(out int v)
                                    {
                                        v = 1;

                                        return v;
                                    }

                                    void M(bool b)
                                    {
                                        int[] a = b
                                                      ? [
                                                            Ov(out int z),
                                                            2
                                                        ]
                                                      : [];
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a collection expression whose element is a conditional expression with a declaration wrapped between
    /// its type and its designation gets one element per line, while the conditional is judged as the line it becomes and
    /// stays on one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-022")]
    [Requirement("FMT-BREAK-056")]
    public void ConditionalInsideAnElementWrappedOnlyInADeclarationStaysOnOneLineWhileTheCollectionExpressionGetsOneElementPerLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 static int Ov(out int v)
                                 {
                                     v = 1;

                                     return v;
                                 }

                                 void M(bool b)
                                 {
                                     int[] a = [b ? Ov(out int
                                         z) : 2, 3];
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    static int Ov(out int v)
                                    {
                                        v = 1;

                                        return v;
                                    }

                                    void M(bool b)
                                    {
                                        int[] a = [
                                                      b ? Ov(out int z) : 2,
                                                      3
                                                  ];
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a collection expression in the expression body of a property, in the expression body of a lambda, and
    /// in a <c>return</c> statement, each wrapped only between the type and the designation of an <c>out</c> argument, gets
    /// one element per line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-022")]
    [Requirement("FMT-BREAK-056")]
    public void CollectionExpressionsInAnExpressionBodyALambdaBodyAndAReturnWrappedOnlyInADeclarationGetOneElementPerLine()
    {
        // Arrange
        const string input = """
                             using System;

                             class C
                             {
                                 static int Ov(out int v)
                                 {
                                     v = 1;

                                     return v;
                                 }

                                 int[] P => [Ov(out int
                                     z), 2];

                                 int[] M()
                                 {
                                     Func<int[]> f = () => [Ov(out int
                                         y), 2];

                                     return [Ov(out int
                                         x), 2];
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                class C
                                {
                                    static int Ov(out int v)
                                    {
                                        v = 1;

                                        return v;
                                    }

                                    int[] P => [
                                                   Ov(out int z),
                                                   2
                                               ];

                                    int[] M()
                                    {
                                        Func<int[]> f = () => [
                                                                  Ov(out int y),
                                                                  2
                                                              ];

                                        return [
                                                   Ov(out int x),
                                                   2
                                               ];
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a collection expression inside an interpolation, wrapped only between the type and the designation of
    /// an <c>out</c> argument, gets one element per line inside the interpolation
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-022")]
    [Requirement("FMT-BREAK-056")]
    public void CollectionExpressionInAnInterpolationWrappedOnlyInADeclarationGetsOneElementPerLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 static int Ov(out int v)
                                 {
                                     v = 1;

                                     return v;
                                 }

                                 void M()
                                 {
                                     string s = $"{(int[])[Ov(out int
                                         z), 2]}";
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    static int Ov(out int v)
                                    {
                                        v = 1;

                                        return v;
                                    }

                                    void M()
                                    {
                                        string s = $"{(int[])[
                                                                 Ov(out int z),
                                                                 2
                                                             ]}";
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a complex element initializer of a dictionary initializer, wrapped only between the type and the
    /// designation of an <c>out</c> argument, gets one element per line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-022")]
    [Requirement("FMT-BREAK-056")]
    public void ComplexElementInitializerWrappedOnlyInADeclarationGetsOneElementPerLine()
    {
        // Arrange
        const string input = """
                             using System.Collections.Generic;

                             class C
                             {
                                 static int Ov(out int v)
                                 {
                                     v = 1;

                                     return v;
                                 }

                                 void M()
                                 {
                                     var d = new Dictionary<int, int> { { Ov(out int
                                         z), 2 } };
                                 }
                             }
                             """;
        const string expected = """
                                using System.Collections.Generic;

                                class C
                                {
                                    static int Ov(out int v)
                                    {
                                        v = 1;

                                        return v;
                                    }

                                    void M()
                                    {
                                        var d = new Dictionary<int, int>
                                                {
                                                    {
                                                        Ov(out int z),
                                                        2
                                                    }
                                                };
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a positional pattern clause inside an element of a collection expression, wrapped only between the
    /// type and the designation of a declaration pattern, gets one subpattern per line, and the collection expression one
    /// element per line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-022")]
    [Requirement("FMT-BREAK-056")]
    public void PositionalPatternInACollectionExpressionWrappedOnlyInADeclarationPatternGetsOneSubpatternPerLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M((int, int) t)
                                 {
                                     bool[] a = [t is (int
                                         p, int q), true];
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M((int, int) t)
                                    {
                                        bool[] a = [
                                                       t is (
                                                                int p,
                                                                int q
                                                            ),
                                                       true
                                                   ];
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a property pattern clause whose brace the author wrote below <c>is</c>, wrapped otherwise only between
    /// the type and the designation of a declaration pattern, gets one subpattern per line, and its brace keeps its own
    /// line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-022")]
    [Requirement("FMT-BREAK-056")]
    public void PropertyPatternWithItsBraceBelowIsAndWrappedOnlyInADeclarationPatternKeepsTheBraceOnItsOwnLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(string s)
                                 {
                                     bool a = s is
                                         { Length: int
                                             n };
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(string s)
                                    {
                                        bool a = s is
                                                   {
                                                       Length: int n
                                                   };
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a property pattern clause behind a type, wrapped only between <c>var</c> and its designation, gets one
    /// subpattern per line, with its brace on its own line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-022")]
    [Requirement("FMT-BREAK-056")]
    public void TypedPropertyPatternWrappedOnlyInAVarPatternGetsOneSubpatternPerLine()
    {
        // Arrange
        const string input = """
                             class P
                             {
                                 public int A { get; set; }

                                 public int B { get; set; }
                             }

                             class C
                             {
                                 void M(object o)
                                 {
                                     bool a = o is P { A: var
                                         x, B: 2 };
                                 }
                             }
                             """;
        const string expected = """
                                class P
                                {
                                    public int A { get; set; }

                                    public int B { get; set; }
                                }

                                class C
                                {
                                    void M(object o)
                                    {
                                        bool a = o is P
                                                   {
                                                       A: var x,
                                                       B: 2
                                                   };
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a positional pattern clause wrapped only between <c>var</c> and its parenthesized designation gets one
    /// subpattern per line, while the parenthesized designation stays on one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-022")]
    [Requirement("FMT-BREAK-056")]
    public void PositionalPatternWrappedOnlyInAVarPatternWithAParenthesizedDesignationGetsOneSubpatternPerLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M((int, (int, int)) u)
                                 {
                                     bool a = u is (1, var
                                         (c, d));
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M((int, (int, int)) u)
                                    {
                                        bool a = u is (
                                                          1,
                                                          var (c, d)
                                                      );
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a parenthesized pattern wrapped only between the type and the designation of a declaration pattern
    /// puts its parenthesis on its own line and its pattern on the line after it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-022")]
    [Requirement("FMT-BREAK-056")]
    public void ParenthesizedPatternWrappedOnlyInADeclarationPatternGetsItsOwnLines()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(object o)
                                 {
                                     bool a = o is (int
                                         i);
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(object o)
                                    {
                                        bool a = o is
                                                   (
                                                       int i
                                                   );
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a list pattern that is an operand of a pattern combinator, wrapped only between <c>var</c> and its
    /// discard designation, gets one element per line, and the chain then starts the combinator on its own line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-022")]
    [Requirement("FMT-BREAK-056")]
    [Requirement("FMT-BREAK-017")]
    public void ListPatternInAPatternChainWrappedOnlyInAVarPatternWrapsTheChain()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int[] xs)
                                 {
                                     bool a = xs is [var
                                         _] or null;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int[] xs)
                                    {
                                        bool a = xs is [
                                                           var _
                                                       ]
                                                    or null;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a property pattern clause of a <c>case</c> label, wrapped only between the type and the designation of
    /// a declaration pattern, gets one subpattern per line while its brace stays on the line of the label, and the section
    /// gets its braces
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-022")]
    [Requirement("FMT-BREAK-056")]
    [Requirement("FMT-SWITCH-004")]
    public void PropertyPatternOfACaseLabelWrappedOnlyInADeclarationPatternKeepsItsBraceOnTheLabelsLine()
    {
        // Arrange
        const string input = """
                             class P
                             {
                                 public int A { get; set; }

                                 public int B { get; set; }
                             }

                             class C
                             {
                                 int M(object o)
                                 {
                                     switch (o)
                                     {
                                         case P { A: int
                                             a }:
                                             return a;
                                     }

                                     return 0;
                                 }
                             }
                             """;
        const string expected = """
                                class P
                                {
                                    public int A { get; set; }

                                    public int B { get; set; }
                                }

                                class C
                                {
                                    int M(object o)
                                    {
                                        switch (o)
                                        {
                                            case P {
                                                     A: int a
                                                 }:
                                                {
                                                    return a;
                                                }
                                        }

                                        return 0;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a list pattern of a <c>case</c> label, wrapped only between <c>var</c> and its designation, gets one
    /// element per line, and the section gets its braces
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-022")]
    [Requirement("FMT-BREAK-056")]
    [Requirement("FMT-SWITCH-004")]
    public void ListPatternOfACaseLabelWrappedOnlyInAVarPatternGetsOneElementPerLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int M(int[] xs)
                                 {
                                     switch (xs)
                                     {
                                         case [var
                                             e, 2]:
                                             return e;
                                     }

                                     return 0;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int M(int[] xs)
                                    {
                                        switch (xs)
                                        {
                                            case [
                                                     var e,
                                                     2
                                                 ]:
                                                {
                                                    return e;
                                                }
                                        }

                                        return 0;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a property pattern clause in a switch expression arm, wrapped only between the type and the
    /// designation of a declaration pattern, gets one subpattern per line, with its brace on its own line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-022")]
    [Requirement("FMT-BREAK-056")]
    public void PropertyPatternOfASwitchExpressionArmWrappedOnlyInADeclarationPatternGetsOneSubpatternPerLine()
    {
        // Arrange
        const string input = """
                             class P
                             {
                                 public int A { get; set; }

                                 public int B { get; set; }
                             }

                             class C
                             {
                                 int M(object o)
                                 {
                                     return o switch
                                     {
                                         P { A: int
                                             a } => a,
                                         _ => 0,
                                     };
                                 }
                             }
                             """;
        const string expected = """
                                class P
                                {
                                    public int A { get; set; }

                                    public int B { get; set; }
                                }

                                class C
                                {
                                    int M(object o)
                                    {
                                        return o switch
                                               {
                                                   P
                                                   {
                                                       A: int a
                                                   } => a,
                                                   _ => 0,
                                               };
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a collection expression written on one line stays on one line when the joined line break stands
    /// outside it: between the type and the name of the field or the local it initializes, or in another argument of the
    /// call it is an argument of
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-022")]
    [Requirement("FMT-BREAK-056")]
    public void CollectionExpressionBehindAJoinedDeclarationHeadOrNextToAJoinedArgumentStaysOnOneLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int[]
                                     F = [1, 2];

                                 static int Ov(out int v)
                                 {
                                     v = 1;

                                     return v;
                                 }

                                 static int N(int a, int[] b)
                                 {
                                     return a;
                                 }

                                 void M()
                                 {
                                     int[]
                                         a = [1, 2];
                                     int j = N(Ov(out int
                                         z), [1, 2]);
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int[] F = [1, 2];

                                    static int Ov(out int v)
                                    {
                                        v = 1;

                                        return v;
                                    }

                                    static int N(int a, int[] b)
                                    {
                                        return a;
                                    }

                                    void M()
                                    {
                                        int[] a = [1, 2];
                                        int j = N(Ov(out int z), [1, 2]);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a declaration pattern wrapped between its type and its designation behind a combinator stays on one
    /// line with the chain, when the property pattern in front of the combinator is written on one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-056")]
    [Requirement("FMT-BREAK-017")]
    public void DeclarationPatternBehindAPropertyPatternOnOneLineInAPatternChainStaysOnOneLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(object o)
                                 {
                                     bool a = o is { } and int
                                         i;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(object o)
                                    {
                                        bool a = o is { } and int i;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a block comment and an end-of-line comment behind the type of an <c>out</c> argument keep the line
    /// break in front of the designation, and the collection expression around it, which spans several lines, gets one
    /// element per line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-022")]
    [Requirement("FMT-BREAK-056")]
    [Requirement("FMT-BREAK-001")]
    public void CommentBehindTheTypeOfADeclarationInsideACollectionExpressionKeepsTheLineBreakAndWrapsTheCollectionExpression()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 static int Ov(out int v)
                                 {
                                     v = 1;

                                     return v;
                                 }

                                 void M()
                                 {
                                     int[] a = [Ov(out int /* c */
                                         z), 2];
                                     int[] b = [Ov(out int // c
                                         y), 2];
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    static int Ov(out int v)
                                    {
                                        v = 1;

                                        return v;
                                    }

                                    void M()
                                    {
                                        int[] a = [
                                                      Ov(out int /* c */
                                                         z),
                                                      2
                                                  ];
                                        int[] b = [
                                                      Ov(out int // c
                                                         y),
                                                      2
                                                  ];
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a <c>#pragma</c> directive between the type and the designation of an <c>out</c> argument keeps its
    /// line breaks, and the collection expression around it, which spans several lines, gets one element per line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-022")]
    [Requirement("FMT-BREAK-056")]
    [Requirement("FMT-BREAK-001")]
    public void DirectiveBehindTheTypeOfADeclarationInsideACollectionExpressionKeepsTheLineBreakAndWrapsTheCollectionExpression()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 static int Ov(out int v)
                                 {
                                     v = 1;

                                     return v;
                                 }

                                 void M()
                                 {
                                     int[] a = [Ov(out int
                             #pragma warning disable CS0168
                                         z), 2];
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    static int Ov(out int v)
                                    {
                                        v = 1;

                                        return v;
                                    }

                                    void M()
                                    {
                                        int[] a = [
                                                      Ov(out int
                                #pragma warning disable CS0168
                                                         z),
                                                      2
                                                  ];
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that formatting a detached property through <see cref="ReihitsuFormatter.FormatNode"/>, as a code fix formats a
    /// detached member, gives its collection expression, wrapped only between the type and the designation of an <c>out</c>
    /// argument, one element per line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-022")]
    [Requirement("FMT-BREAK-056")]
    public void FormatNodeLaysOutACollectionExpressionWrappedOnlyInADeclarationOneElementPerLine()
    {
        const string input = "class C\n{\n    int[] P => [Ov(out int\n        z), 2];\n}";
        const string expected = "    int[] P => [\n                   Ov(out int z),\n                   2\n               ];";

        foreach (var endOfLine in _lineEndings)
        {
            var tree = CSharpSyntaxTree.ParseText(NormalizeLineEndings(input, endOfLine), cancellationToken: TestContext.CancellationToken);
            var target = tree.GetRoot(TestContext.CancellationToken).DescendantNodes().OfType<PropertyDeclarationSyntax>().Single();

            var result = ReihitsuFormatter.FormatNode(target, cancellationToken: TestContext.CancellationToken).Output;

            Assert.AreEqual(NormalizeLineEndings(expected, endOfLine), result.ToFullString().TrimEnd('\r', '\n'), $"Unexpected output under {DescribeLineEnding(endOfLine)} line endings.");
        }
    }

    #endregion // Tests
}